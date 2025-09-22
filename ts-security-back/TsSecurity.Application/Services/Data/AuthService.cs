using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Auth;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class AuthService : IAuthService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ISecurityRepository _securityRepository;
        private readonly IJwtService _jwtService;
        private readonly IGeneratorService _generatorService;


        private readonly IRequestContextService _requestContextService;

        public AuthService(
            IUnitOfWork unitOfWork, 
            IUsuarioRepository usuarioRepository,
            ISecurityRepository securityRepository,
            IJwtService jwtService,
            IGeneratorService generatorService,


            IRequestContextService requestContextService
        )
        {
            _unitOfWork = unitOfWork;
            _usuarioRepository = usuarioRepository;
            _securityRepository = securityRepository;
            _jwtService = jwtService;
            _generatorService = generatorService;
            
            _requestContextService = requestContextService;
        }

        public async Task<Response<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken)
        {
            // Busca empresa por codigo
            var empresa = await _unitOfWork.Repository<Empresa>().GetAsync(x => x.Codigo == request.CodigoEmpresa, cancellationToken);
            if (empresa is null)
            {
                return Response<AuthResponseDto>.Failure("La empresa no se encuentra registrada.");
            }

            // Busca por login
            var usuario = await _unitOfWork.Repository<Usuario>().GetAsync(u => u.Login == request.Login && u.Empresa.Codigo  == request.CodigoEmpresa, cancellationToken);
            if (usuario is null)
            {
                await RegistrarHistorialAcceso(
                   request.Login,
                   false,
                   null,
                   MessageConstant.MESSAGE_CREDENCIALES_INVALIDAS,
                   cancellationToken
               );
                return Response<AuthResponseDto>.Failure(MessageConstant.MESSAGE_CREDENCIALES_INVALIDAS);
            }

            // Verificar si esta activo
            if (usuario.Estado == 0)
            {
                await RegistrarHistorialAcceso(
                    request.Login,
                    false,
                    usuario.Id,
                    MessageUsuario.BLOCKED,
                    cancellationToken
                );

                return Response<AuthResponseDto>.Failure(MessageUsuario.BLOCKED);
            }

            // Comprobar la contraseniahash 
            bool isValidContrasenia = _generatorService.VerifyPassword(usuario.ContraseniaHash, request.Contrasenia);
            if (!isValidContrasenia)
            {
                // Obtener cantidad de intentos Login
                var parametroMaxIntentos = await _unitOfWork.Repository<Parametro>().GetAsync(x => x.Estado > 0 && !x.EsEliminado && x.CodigoParametro == ParametroConstant.ConfigSeguridad.MAX_INTENTOS_LOGIN && x.CodigoPadreParametro == ParametroConstant.CONFIG_SEGURIDAD, cancellationToken);
                int maxIntentosLogin = parametroMaxIntentos?.ValorEnteroParametro ?? 3;


                usuario.IntentosFallidosLogin++;
                if (usuario.IntentosFallidosLogin >= maxIntentosLogin)
                {
                    usuario.Estado = 0;
                    await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                        u => u.IntentosFallidosLogin,
                        u => u.Estado
                    );

                    await RegistrarHistorialAcceso(
                        request.Login,
                        false,
                        usuario.Id,
                        MessageConstant.MESSAGE_BLOCKED_BY_LOGIN_ATTEMPTS,
                        cancellationToken
                    );

                    return Response<AuthResponseDto>.Failure(MessageConstant.MESSAGE_BLOCKED_BY_LOGIN_ATTEMPTS);
                }
                await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                    u => u.IntentosFallidosLogin
                );

                int restantes = maxIntentosLogin - usuario.IntentosFallidosLogin;
                await RegistrarHistorialAcceso(
                        request.Login,
                        false,
                        usuario.Id,
                        string.Format(MessageConstant.MESSAGE_INVALID_CREDENTIALS_WITH_ATTEMPTS, restantes),
                        cancellationToken
                    );

                return Response<AuthResponseDto>.Failure(
                    string.Format(MessageConstant.MESSAGE_INVALID_CREDENTIALS_WITH_ATTEMPTS, restantes)
                );
            }

            // Si es valido reinicia intentos
            usuario.IntentosFallidosLogin = 0;
            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                u => u.IntentosFallidosLogin
            );

            // Verifica las restricciones del usuario
            var fechaActual = DateTime.Now;
            var restriccionAcceso = await _unitOfWork.Repository<RestriccionAcceso>().GetAsync(
                                        u => u.UsuarioId == usuario.Id &&
                                        u.FechaInicio <= fechaActual && u.FechaFin >= fechaActual
                                    , cancellationToken);

            if (restriccionAcceso is not null)
            {
                return Response<AuthResponseDto>.Failure(string.Format(MessageConstant.MESSAGE_RESTRICCION_RANGO_FECHAS, restriccionAcceso.FechaInicio.ToString("dd/MM/yyyy"), restriccionAcceso.FechaFin.ToString("dd/MM/yyyy")));
            }

            var loginDto = await _securityRepository.GetLogin(usuario.Id, cancellationToken);
            if (loginDto is null)
            {
                return Response<AuthResponseDto>.Failure(MessageConstant.MESSAGE_CREDENCIALES_INVALIDAS);
            }

            // Genera token 
            DateTime vigencia = new DateTime();
            int expiracionEnMinutos = 60;
            var token = _jwtService.CreateToken(loginDto, ref vigencia, ref expiracionEnMinutos);


            var response = new AuthResponseDto()
            {
                Token = token,
                ExpiresInMinutes = expiracionEnMinutos,
                Usuario = new AuthUsuarioResponseDto()
                {
                    Id = loginDto.Id,
                    Login = loginDto.NombreUsuario,
                    NombreCompleto = loginDto.NombreCompleto,
                    EmpresaId = loginDto.EmpresaId,
                    NombreEmpresa = loginDto.NombreEmpresa,
                    RolId = loginDto.RolId,
                    NombreRol = loginDto.NombreRol,
                    UsarMFA = loginDto.UsarMFA,
                    MfaHabilitado = loginDto.MfaHabilitado
                }
            };

            await RegistrarHistorialAcceso(
                request.Login,
                true,
                usuario.Id,
                MessageConstant.MESSAGE_LOGIN_SUCCESS,
                cancellationToken
            );

            return Response<AuthResponseDto>.Success(response, MessageConstant.MESSAGE_LOGIN_SUCCESS);
        }

        // Metodos privados
        private async Task RegistrarHistorialAcceso(
            string loginUsuario,
            bool exitoso,
            int? usuarioId,
            string detalle,
            CancellationToken cancellationToken)
        {
            var historial = new HistorialAcceso
            {
                FechaAcceso = DateTime.Now,
                LoginUsuario = loginUsuario,
                TipoAcceso = 1,
                Exitoso = exitoso,
                UsuarioId = usuarioId,
                AplicacionId = 1,
                EmpresaId = 1,
                DireccionIp = _requestContextService.GetIp(),
                Detalle = detalle
            };

            await _unitOfWork.Repository<HistorialAcceso>().AddAsync(historial, cancellationToken);
        }
    }
}
