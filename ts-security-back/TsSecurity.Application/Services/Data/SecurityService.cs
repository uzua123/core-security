using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Email;
using TsSecurity.Application.DTOs.Recurso;
using TsSecurity.Application.DTOs.Security;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class SecurityService : ISecurityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRecursoRepository _recursoRepository;
        private readonly IPermisoRepository _permisoRepository;
        private readonly ISecurityRepository _securityRepository;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IGeneratorService _generatorService;
        private readonly IHtmlTemplateService _htmlTemplateService;

        private readonly IRequestContextService _requestContextService;
        public SecurityService(
            IUnitOfWork unitOfWork,
            IRecursoRepository recursoRepository,
            IPermisoRepository permisoRepository,
            ISecurityRepository securityRepository,
            IJwtService jwtService,
            IEmailService emailService,
            IGeneratorService generatorService,
            IHtmlTemplateService htmlTemplateService,
            IRequestContextService requestContextService
            )
        {
            _unitOfWork = unitOfWork;
            _recursoRepository = recursoRepository;
            _permisoRepository = permisoRepository;
            _securityRepository = securityRepository;
            _jwtService = jwtService;
            _emailService = emailService;
            _generatorService = generatorService;
            _htmlTemplateService = htmlTemplateService;

            _requestContextService = requestContextService;
        }
        public async Task<Response<LoginDto>> LoginAsync(SecurityLoginRequestDto request, CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().GetAsync(
                                        u => u.Login == request.Usuario
                                    , cancellationToken);

            if (usuario is null)
            {
                await RegistrarHistorialAcceso(
                    request.Usuario,
                    false,
                    null,
                    MessageConstant.MESSAGE_CREDENCIALES_INVALIDAS,
                    cancellationToken
                );
                return Response<LoginDto>.Failure(MessageConstant.MESSAGE_CREDENCIALES_INVALIDAS);
            }

            if (usuario.Estado == 0)
            {
                await RegistrarHistorialAcceso(
                    request.Usuario,
                    false,
                    usuario.Id,
                    MessageUsuario.BLOCKED,
                    cancellationToken
                );

                return Response<LoginDto>.Failure(MessageUsuario.BLOCKED);
            }


            bool isValidContrasenia = _generatorService.VerifyPassword(usuario.ContraseniaHash, request.Contrasenia);
            if (!isValidContrasenia)
            {
                // Obtener cantidad de intentos Login
                var parametroMaxIntentos = await _unitOfWork.Repository<Parametro>().GetAsync(x =>x.Estado >0 && !x.EsEliminado && x.CodigoParametro == ParametroConstant.ConfigSeguridad.MAX_INTENTOS_LOGIN && x.CodigoPadreParametro == ParametroConstant.CONFIG_SEGURIDAD, cancellationToken);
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
                        request.Usuario,
                        false,
                        usuario.Id,
                        MessageConstant.MESSAGE_BLOCKED_BY_LOGIN_ATTEMPTS,
                        cancellationToken
                    );
                    return Response<LoginDto>.Failure(MessageConstant.MESSAGE_BLOCKED_BY_LOGIN_ATTEMPTS);
                }
                await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario,
                    u => u.IntentosFallidosLogin
                );

                int restantes = maxIntentosLogin - usuario.IntentosFallidosLogin; 
                
                await RegistrarHistorialAcceso(
                    request.Usuario,
                    false,
                    usuario.Id,
                    string.Format(MessageConstant.MESSAGE_INVALID_CREDENTIALS_WITH_ATTEMPTS, restantes),
                    cancellationToken
                );

                return Response<LoginDto>.Failure(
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
                return Response<LoginDto>.Failure(string.Format(MessageConstant.MESSAGE_RESTRICCION_RANGO_FECHAS, restriccionAcceso.FechaInicio.ToString("dd/MM/yyyy"), restriccionAcceso.FechaFin.ToString("dd/MM/yyyy")));
            }

            // Verifica si esta abierta la session para el usuario
            var listPataformaToken = await _unitOfWork.Repository<PlataformaToken>().GetAllAsync(
                                x => x.Estado == 1 && x.UsuarioId == usuario.Id,
                                cancellationToken);

            foreach (var item in listPataformaToken)
            {
                if (item.FechaCreacion.AddMinutes(item.VidaToken) > fechaActual)
                {
                    return Response<LoginDto>.Failure("El usuario ya tiene la sesión abierta.");
                }
                else
                {
                    item.Estado = 0;
                    item.FechaModificacion = fechaActual;
                    item.UsuarioModificacion = usuario.Login;
                    await _unitOfWork.Repository<PlataformaToken>().UpdatePartialAsync(
                         item,
                         x => x.Estado,
                         x => x.UsuarioModificacion,
                         x => x.FechaModificacion
                     );
                }
            }

            var loginDto = await _securityRepository.GetLogin(usuario.Id, cancellationToken);
            if (loginDto is null)
            {
                return Response<LoginDto>.Failure(MessageConstant.MESSAGE_CREDENCIALES_INVALIDAS);
            }

            // Generar Token
            DateTime vigencia = new DateTime();
            int expiracionEnMinutos = 60;
            var token = _jwtService.CreateToken(loginDto, ref vigencia, ref expiracionEnMinutos);
            loginDto.Token = token;
            loginDto.Expira = vigencia;

            #region Implementacion registrar token
            // Registrar Token
            var nuevoPlataformaToken = new PlataformaToken()
            {
                UsuarioId = usuario.Id,
                Token = token,
                VidaToken = expiracionEnMinutos,
                Estado = 1,
                UsuarioCreacion = usuario.Login,
                FechaCreacion = DateTime.Now
            };
            var resultPlataforma= await _unitOfWork.Repository<PlataformaToken>().AddAsync(nuevoPlataformaToken, cancellationToken);
            if (resultPlataforma.Id == 0)
            {
                return Response<LoginDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }
            #endregion

            await RegistrarHistorialAcceso(
                    request.Usuario,
                    true,
                    usuario.Id,
                    MessageConstant.MESSAGE_LOGIN_SUCCESS,
                    cancellationToken
                );
            return Response<LoginDto>.Success(loginDto, MessageConstant.MESSAGE_LOGIN_SUCCESS);
        }

        public async Task<Response<List<SecurityMenuItemDto>>> GetMenuByRolAsync(int rolId, CancellationToken cancellationToken)
        {
            List<SecurityMenuItemDto> result = new List<SecurityMenuItemDto>();
            if (rolId <= 0)
            {
                return Response<List<SecurityMenuItemDto>>.Failure(MessageUsuarioRol.NOT_ASSIGNED);
            }

            var menus = await _recursoRepository.GetRecursosMenuPermitidosPorRolAsync(rolId);
            if (menus is null || !menus.Any())
            {
                return Response<List<SecurityMenuItemDto>>.Success(new List<SecurityMenuItemDto>(), MessageConstant.MESSAGE_QUERY_SUCCESS);
            }

            // Obtiene los padres de los menus
            var listMenusConPadres = new List<RecursoMenuByRolDto>();
            foreach (var item in menus)
            {
                listMenusConPadres.Add(item);
                if (item.RecursoPadreId != null && item.RecursoPadreId >= 0)
                {
                    await AgregarPadresRecursivosAsync(listMenusConPadres, item.RecursoPadreId, cancellationToken);
                }

            }

            menus = new List<RecursoMenuByRolDto>();
            menus = listMenusConPadres;

            var accionesMenu = await _permisoRepository.GetAccionesByRol(rolId, cancellationToken);

            // Agrupar acciones por MenuId
            var accionesPorMenu = accionesMenu
                .GroupBy(a => a.RecursoId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.CodigoAccion).ToList());

            // Crear un diccionario para mapear cada menú por su ID
            var menuMap = menus.ToDictionary(m => m.RecursoId, m => m);
            // Identificar los menús raíz (sin padre)
            var rootMenus = menus.Where(m => m.RecursoPadreId == 0).ToList();

            // Construir el menú recursivamente
            result = BuildMenuTree(rootMenus, menuMap, accionesPorMenu);


            return Response<List<SecurityMenuItemDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        private List<SecurityMenuItemDto> BuildMenuTree(List<RecursoMenuByRolDto> parentMenus, Dictionary<int, RecursoMenuByRolDto> menuMap, Dictionary<int, List<string>> accionesPorMenu)
        {
            var menuItems = new List<SecurityMenuItemDto>();

            foreach (var parentMenu in parentMenus)
            {
                // Validar que el menú padre exista en el mapa
                if (!menuMap.ContainsKey(parentMenu.RecursoId))
                {
                    continue;
                }

                // Obtener las acciones del menú actual si existen
                accionesPorMenu.TryGetValue(parentMenu.RecursoId, out var acciones);

                // Crear el nodo actual
                var menuItem = new SecurityMenuItemDto
                {
                    Label = parentMenu.Descripcion,
                    To = parentMenu.EnlaceEnrutador,
                    Icon = "",
                    Items = null,
                    Actions = acciones
                };

                // Buscar hijos del menú actual
                var childMenus = menuMap.Values
                    .Where(child => child.RecursoPadreId == parentMenu.RecursoId)
                    .OrderBy(child => child.Orden)
                    .ToList();

                // Si hay hijos, construir recursivamente y asignar a Items
                if (childMenus.Any())
                {
                    menuItem.Items = BuildMenuTree(childMenus, menuMap, accionesPorMenu);
                }

                // Agregar el nodo al resultado
                menuItems.Add(menuItem);
            }

            return menuItems;
        }

        private async Task AgregarPadresRecursivosAsync(List<RecursoMenuByRolDto> lista, int? recursoPadreId, CancellationToken cancellationToken)
        {
            if (recursoPadreId is null || recursoPadreId < 0)
                return;

            var padre = await _unitOfWork.Repository<Recurso>().GetAsync(x => x.Id == recursoPadreId, cancellationToken);
            if (padre is null)
                return;

            var dto = new RecursoMenuByRolDto
            {
                RecursoId = padre.Id,
                RecursoPadreId = padre.RecursoPadreId ?? 0,
                Nombre = padre.Nombre,
                Descripcion = padre.Descripcion,
                EnlaceEnrutador = padre.EnlaceEnrutador,
                Orden = padre.Orden
            };

            // Evita duplicados
            if (!lista.Any(x => x.RecursoId == dto.RecursoId))
            {
                lista.Add(dto);
                await AgregarPadresRecursivosAsync(lista, dto.RecursoPadreId, cancellationToken);
            }
        }



        public async Task<Response<int>> ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().GetAsync(u => u.Correo == request.Correo, cancellationToken);
            if (usuario is null)
            {
                return Response<int>.Failure("No existe ningún usuario asociado al correo");
            }

            string codigoCambioContrasenia = _generatorService.GenerateCode();

            // Registrar la recuperacion
            var recuperacionContrasenia = new RecuperacionContrasenia()
            {
                UsuarioId = usuario.Id,
                Token = _generatorService.HashToken(codigoCambioContrasenia),
                FechaExpiracion = DateTime.Now.AddMinutes(5)
            };

            var result = await _unitOfWork.Repository<RecuperacionContrasenia>().AddAsync(recuperacionContrasenia, cancellationToken);
            if (result.Id == 0)
            {
                return Response<int>.Failure("No existe ningún usuario asociado al correo");
            }

            var emailCambioContrasenia = new EmailCambioContraseniaDto()
            {
                NombreUsuario = usuario.Nombres + " " + usuario.ApellidoPaterno + " " + usuario.ApellidoMaterno,
                CorreoUsuario = usuario.Correo,
                CodigoReseteoContrasenia = codigoCambioContrasenia
            };

            bool resultCorreo = await EnviarCorreo(emailCambioContrasenia, cancellationToken);
            if (!resultCorreo)
            {
                Response<int>.Success(usuario.Id, "El correo no se envió el correo.");
            }

            return Response<int>.Success(1, MessageRecuperacion.CODE_SENT);
        }

        private async Task<bool> EnviarCorreo(EmailCambioContraseniaDto email, CancellationToken cancellationToken)
        {
            var (subject, htmlBody) = await _htmlTemplateService.RecuperarContraseniaAsync(new List<TemplatePlaceholderDto>
            {
                new() { Marcador = "[USUARIO]", Valor = email.NombreUsuario },
                new() { Marcador = "[CODIGO]", Valor = email.CodigoReseteoContrasenia }
            });

            var emailDto = new EmailDto
            {
                To = new List<string> { email.CorreoUsuario },
                Message = new EmailMessageDto
                {
                    Subject = subject,
                    Body = new MailBodyDto
                    {
                        Format = EnumBodyMail.Html,
                        Value = htmlBody
                    },
                    Attachment = new List<MailAttachmentDto>()
                }
            };

            return await _emailService.SendMailAsync(emailDto, cancellationToken);
        }

        public async Task<Response<int>> ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken)
        {
            var usuario = await _unitOfWork.Repository<Usuario>().GetAsync(
                                       u => u.Correo == request.CorreoUsuario
                                   );
            if (usuario is null)
            {
                return Response<int>.Failure("No existe ningún usuario asociado al correo");
            }

            // Obtener datos recuperacion contrasenia
            var recuperacionContrasenia = await _unitOfWork.Repository<RecuperacionContrasenia>().GetAsync(
                                       u => u.UsuarioId == usuario.Id &&
                                       !u.EsUsado &&
                                       u.FechaExpiracion > DateTime.Now
                                   );
            if (recuperacionContrasenia is null || !_generatorService.VerificarToken(request.CodigoReseteoContrasenia, recuperacionContrasenia.Token))
            {
                return Response<int>.Failure(MessageRecuperacion.CODE_INVALID);
            }

            string contraseniaHash = _generatorService.HashPassword(request.Contrasenia);

            usuario.ContraseniaHash = contraseniaHash;
            usuario.FechaModificacion = DateTime.Now;
            usuario.UsuarioModificacion = "Sistema";
            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario, x => x.ContraseniaHash, x => x.FechaModificacion, x => x.UsuarioModificacion);

            int result = await _unitOfWork.Repository<RecuperacionContrasenia>().DeleteAsync(recuperacionContrasenia, cancellationToken);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(1, MessageRecuperacion.PASSWORD_CHANGED);
        }

        public async Task<Response<List<string>>> GetAccionesByRecurso(AccionesByRecursoRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.CodigoRecurso))
            {
                return Response<List<string>>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var result = await _securityRepository.GetAccionesByRecurso(request.CodigoRecurso);

            return Response<List<string>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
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

        public async Task<Response<bool>> LogoutAsync(int usuarioId, string nombreUsuario, CancellationToken cancellationToken)
        {
            var plataformaToken = await _unitOfWork.Repository<PlataformaToken>().GetAsync(
                                        x =>x.Estado == 1 && x.UsuarioId == usuarioId 
                                    , cancellationToken);

            if (plataformaToken is null)
            {
                return Response<bool>.Failure("Sesión no encontrada o ya cerrada");
            }

            plataformaToken.Estado = 0;
            plataformaToken.UsuarioModificacion = nombreUsuario;
            plataformaToken.FechaModificacion = DateTime.UtcNow;

            await _unitOfWork.Repository<PlataformaToken>().UpdatePartialAsync(plataformaToken,
                x => x.Estado,
                x => x.UsuarioModificacion,
                x => x.FechaModificacion
            );

            return Response<bool>.Success(true, "La sesión ha sido cerrado correctamente.");
        }
    }
}
