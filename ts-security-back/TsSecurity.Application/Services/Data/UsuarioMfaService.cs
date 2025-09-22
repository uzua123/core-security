using Google.Authenticator;
using Org.BouncyCastle.Asn1.Ocsp;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Mfa;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class UsuarioMfaService : IUsuarioMfaService
    {
        private readonly IUnitOfWork _unitOfWork;



        private readonly IRequestContextService _requestContextService;
        public UsuarioMfaService(
            IUnitOfWork unitOfWork,
            IRequestContextService requestContextService
        )
        {
            _unitOfWork = unitOfWork;
            _requestContextService = requestContextService;
        }

        public async Task<Response<MfaConfiguraResponseDto>> GenerarConfiguracionMfaAsync(int usuarioId, CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(usuarioId, cancellationToken);
            if (usuario is null)
            {
                return Response<MfaConfiguraResponseDto>.Failure("Usuario no encontrado.");
            }

            var claveSecreta = Guid.NewGuid().ToString().Replace("-", "").ToString().ToUpper();
            usuario.ClaveSecretaMFA = claveSecreta;

            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario, u => u.ClaveSecretaMFA);

            string issuer = "TsSecurity";

            var twoFactorAuthenticator = new TwoFactorAuthenticator();
            var setupCode = twoFactorAuthenticator.GenerateSetupCode(issuer, usuario.Login, claveSecreta, false, 3);
            
            var result = new MfaConfiguraResponseDto
            {
                Cuenta = setupCode.Account,
                ClaveManual = setupCode.ManualEntryKey,
                QrBase64 = setupCode.QrCodeSetupImageUrl
            };

            return Response<MfaConfiguraResponseDto>.Success(result, MessageConstant.MESSAGE_SUCCESS);
        }

        public async Task<Response<bool>> HabilitarMfaAsync(int usuarioId, string codigo,CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(usuarioId, cancellationToken);
            if (usuario is null)
            {
                return Response<bool>.Failure("Usuario no encontrado.");
            }

            if (usuario.ClaveSecretaMFA == null)
            {
                return Response<bool>.Failure("No hay clave secreta configurada.");
            }

            // Validar con Google.Authenticator
            var twoFactor = new TwoFactorAuthenticator();
            var resultado = twoFactor.ValidateTwoFactorPIN(usuario.ClaveSecretaMFA, codigo);
            if (!resultado)
            {
                return Response<bool>.Failure("La clave dinámica es inválida.");
            }

            // Habilitar MFA
            usuario.MfaHabilitado = true;
            usuario.TipoMFA = 1;
            usuario.UltimaValidacionMFA = DateTime.UtcNow;
            usuario.IntentosFallidosMFA = 0;

            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(
                usuario,
                u => u.MfaHabilitado,
                u => u.TipoMFA,
                u => u.UltimaValidacionMFA,
                u => u.IntentosFallidosMFA
            );

            return Response<bool>.Success(true, MessageConstant.MESSAGE_MFA_ENABLED);
        }

        public async Task<Response<bool>> DeshabilitarMfaAsync(int usuarioId, string codigo, CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(usuarioId, cancellationToken);
            if (usuario is null)
            {
                return Response<bool>.Failure("Usuario no encontrado.");
            }

            if (!usuario.MfaHabilitado)
            {
                return Response<bool>.Failure("El MFA ya está deshabilitado.");
            }

            // Validar con Authenticator
            var twoFactor = new TwoFactorAuthenticator();
            var resultado = twoFactor.ValidateTwoFactorPIN(usuario.ClaveSecretaMFA, codigo);
            if (!resultado)
            {
                return Response<bool>.Failure("La clave dinámica es inválida.");
            }

            usuario.MfaHabilitado = false;
            usuario.TipoMFA = 0;
            usuario.ClaveSecretaMFA = null;
            usuario.UltimaValidacionMFA = null;
            usuario.IntentosFallidosMFA = 0;

            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario, 
                 u => u.MfaHabilitado,
                 u => u.TipoMFA,
                 u => u.ClaveSecretaMFA,
                 u => u.UltimaValidacionMFA,
                 u => u.IntentosFallidosMFA
            );

            return Response<bool>.Success(true, MessageConstant.MESSAGE_SUCCESS);
        }

        public async Task<Response<bool>> ValidarCodigoMfaAsync(int usuarioId, string codigo, CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(usuarioId, cancellationToken);
            if (usuario == null || !usuario.MfaHabilitado || string.IsNullOrEmpty(usuario.ClaveSecretaMFA))
            {
                return Response<bool>.Failure("Usuario no encontrado.");
            }

            // Validar con Authenticator
            var twoFactor = new TwoFactorAuthenticator();
            var esValido = twoFactor.ValidateTwoFactorPIN(usuario.ClaveSecretaMFA, codigo);

            if (!esValido)
            {
                // Obtener cantidad de intentos Login
                var parametroMaxIntentos = await _unitOfWork.Repository<Parametro>().GetAsync(x => x.Estado > 0 && !x.EsEliminado && x.CodigoParametro == ParametroConstant.ConfigSeguridad.MAX_INTENTOS_MFA && x.CodigoPadreParametro == ParametroConstant.CONFIG_SEGURIDAD, cancellationToken);
                int maxIntentosMfa = parametroMaxIntentos?.ValorEnteroParametro ?? 3;


                usuario.IntentosFallidosMFA++;

                await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                    u => u.IntentosFallidosMFA,
                    u => u.UltimaValidacionMFA
                );

                if (usuario.IntentosFallidosMFA >= maxIntentosMfa)
                {
                    usuario.Estado = 0;
                    await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                        u => u.Estado
                    );

                    await RegistrarHistorialAcceso(
                       usuario.Login,
                       false,
                       usuario.Id,
                       MessageConstant.MESSAGE_BLOCKED_BY_MFA_ATTEMPTS,
                       cancellationToken
                   );

                    return Response<bool>.Failure(MessageConstant.MESSAGE_BLOCKED_BY_MFA_ATTEMPTS);
                }

                int restantes = maxIntentosMfa - usuario.IntentosFallidosMFA;
                await RegistrarHistorialAcceso(
                      usuario.Login,
                      false,
                      usuario.Id,
                      string.Format(MessageConstant.MESSAGE_DYNAMIC_KEY_INVALID_WITH_ATTEMPTS, restantes),
                      cancellationToken
                  );
                return Response<bool>.Failure(
                    string.Format(MessageConstant.MESSAGE_DYNAMIC_KEY_INVALID_WITH_ATTEMPTS, restantes)
                );
            }

            usuario.IntentosFallidosMFA = 0;
            usuario.UltimaValidacionMFA = DateTime.Now;

            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                u => u.IntentosFallidosMFA,
                u => u.UltimaValidacionMFA
            );

            await RegistrarHistorialAcceso(
                usuario.Login,
                true,
                usuario.Id,
                MessageConstant.MESSAGE_DYNAMIC_KEY_VALID,
                cancellationToken
            );

            return Response<bool>.Success(true, MessageConstant.MESSAGE_DYNAMIC_KEY_VALID);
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
