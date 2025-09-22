using DocumentFormat.OpenXml.Office2010.Excel;
using Mapster;
using MediatR;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs;
using TsSecurity.Application.DTOs.Common;
using TsSecurity.Application.DTOs.Email;
using TsSecurity.Application.DTOs.Usuario;
using TsSecurity.Application.Interfaces.Repositories;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Domain.Entities;

namespace TsSecurity.Application.Services.Data
{
    public class UsuarioService: IUsuarioService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUsuarioContextService _usuarioContextService;
        private readonly IGeneratorService _generatorService;
        private readonly IEmailService _emailService;
        private readonly IHtmlTemplateService _htmlTemplateService;

        public UsuarioService(
            IUnitOfWork unitOfWork, 
            IUsuarioRepository usuarioRepository,
            IUsuarioContextService usuarioContextService,
            IGeneratorService generatorService,
            IEmailService emailService,
            IHtmlTemplateService htmlTemplateService)
        {
            _unitOfWork = unitOfWork;
            _usuarioRepository = usuarioRepository;
            _usuarioContextService = usuarioContextService;
            _generatorService = generatorService;
            _emailService = emailService;
            _htmlTemplateService = htmlTemplateService;
        }

        public async Task<Response<int>> CreateAsync(UsuarioCreateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioCreacion = _usuarioContextService.NombreCompleto;
            if (usuarioCreacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            var usuarioExistente = await _unitOfWork.Repository<Usuario>().GetAsync(
                                        u => u.EmpresaId == request.EmpresaId &&
                                             (u.NumeroDocumento.Trim() == request.NumeroDocumento.Trim() ||
                                              u.Login.Trim() == request.Login.Trim()

                                              )
                                    );

            if (usuarioExistente != null)
            {
                if (usuarioExistente.NumeroDocumento.Trim() == request.NumeroDocumento.Trim())
                {
                    return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_DOCUMENT);
                }

                return Response<int>.Failure(MessageConstant.MESSAGE_LOGIN_USUARIO_EXIST.Replace(".", ": " + request.Login));
            }

            string claveSegura = _generatorService.GeneratePassword();
            string contraseniaHash = _generatorService.HashPassword(claveSegura);


            var usuario = request.Adapt<Usuario>();
            usuario.Estado = (byte)(request.Estado ? 1 : 0);
            usuario.UsuarioCreacion = usuarioCreacion;
            usuario.FechaCreacion = DateTime.Now;
            usuario.ContraseniaHash = contraseniaHash;

            var result = await _unitOfWork.Repository<Usuario>().AddAsync(usuario);
            if (result.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            if (!string.IsNullOrEmpty(usuario.Correo))
            {
                // Envia correo de bienvenida
                var resultCorreo = await EnviarCorreoBienvenidaAsync(new UsuarioCorreoBienvenidaRequest()
                {
                    UsuarioId = usuario.Id
                }, cancellationToken);
                if (!resultCorreo.IsSuccess)
                {
                    Response<int>.Success(usuario.Id, MessageUsuario.CREATED_BUT_EMAIL_FAILED);
                } 
            }

            return Response<int>.Success(result.Id, MessageConstant.MESSAGE_SAVE_SUCCESS);
        }

        public async Task<Response<int>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var usuarioModificacion = _usuarioContextService.NombreCompleto;
            if (usuarioModificacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            if (id <= 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(id, cancellationToken);
            if (usuario is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            bool existUsuarioAsignado = await _unitOfWork.Repository<UsuarioRol>().ExistAsync(e => e.UsuarioId == id, cancellationToken);
            if (!existUsuarioAsignado)
            {
                int result = await _unitOfWork.Repository<Usuario>().DeleteAsync(usuario, cancellationToken);
                if (result == 0)
                {
                    return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
                }
                return Response<int>.Success(usuario.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
            }

            usuario.EsEliminado = true;
            usuario.FechaModificacion = DateTime.Now;
            usuario.UsuarioModificacion = usuarioModificacion;
            await _unitOfWork.Repository<Usuario>().UpdatePartialAsync(usuario, e => e.EsEliminado, e => e.FechaModificacion, e => e.UsuarioModificacion);

            return Response<int>.Success(usuario.Id, MessageConstant.MESSAGE_DELETE_SUCCESS);
        }

        public async Task<Response<bool>> EnviarCorreoBienvenidaAsync(UsuarioCorreoBienvenidaRequest request, CancellationToken cancellationToken)
        {
            if (request.UsuarioId <= 0)
            {
                return Response<bool>.Failure(MessageUsuario.NOT_EXISTS);
            }

            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(request.UsuarioId, cancellationToken);
            if (usuario is null)
            {
                return Response<bool>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            if (string.IsNullOrEmpty(usuario.Correo))
            {
                return Response<bool>.Failure("El usuario no tiene un correo asociado.");
            }

            // Parametro
            var parametro = await _unitOfWork.Repository<Parametro>()
                .GetAsync(x => x.Estado > 0 && 
                    !x.EsEliminado && 
                    x.CodigoParametro == ParametroConstant.ConfigSeguridad.CODIGO_SEGURIDAD_MINUTOS && 
                    x.CodigoPadreParametro == ParametroConstant.CONFIG_SEGURIDAD, 
                cancellationToken);

            int tiempoExpiracionEnMinuto = parametro?.ValorEnteroParametro ?? 5;


            // Registrar la recuperacion
            string codigoEstableceContrasenia = _generatorService.GenerateCode();
            var recuperacionContrasenia = new RecuperacionContrasenia()
            {
                UsuarioId = request.UsuarioId,
                Token = _generatorService.HashToken(codigoEstableceContrasenia),
                FechaExpiracion = DateTime.Now.AddMinutes(tiempoExpiracionEnMinuto)
            };

            var resultRecuperacion = await _unitOfWork.Repository<RecuperacionContrasenia>().AddAsync(
                                      recuperacionContrasenia, cancellationToken
                                   );
            if (resultRecuperacion.Id == 0)
            {
                return Response<bool>.Failure("Error en el proceso de envío de correo de bienvenida.");
            }

            // Enviar correo
            var emailBienvenida = new EmailBienvenidaDto()
            {
                NombreUsuario = usuario.Nombres + " " + usuario.ApellidoPaterno + " " + usuario.ApellidoMaterno,
                CorreoUsuario = usuario.Correo,
                Codigo = codigoEstableceContrasenia,
                Login = usuario.Login
            };

            bool enviado = await EnviarCorreo(emailBienvenida, cancellationToken);
            return enviado
                ? Response<bool>.Success(true, MessageUsuario.EMAIL_SENT)
                : Response<bool>.Failure(MessageUsuario.EMAIL_FAILED);
        }

        public async Task<Response<UsuarioByIdDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return Response<UsuarioByIdDto>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(id, cancellationToken);
            if (usuario is null)
            {
                return Response<UsuarioByIdDto>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            var result = usuario.Adapt<UsuarioByIdDto>();

            return Response<UsuarioByIdDto>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<PaginatedList<UsuarioPaginatedDto>>> GetPaginatedAsync(UsuarioPaginatedRequest request, CancellationToken cancellationToken)
        {
            var result = await _usuarioRepository.GetPaginated(request.PageNumber, request.PageSize, request.SortField, request.SortOrder, request.TextSearch, cancellationToken);

            return Response<PaginatedList<UsuarioPaginatedDto>>.Success(result, result.TotalCount == 0 ? MessageConstant.MESSAGE_QUERY_EMPTY : MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<List<SelectItemDto>>> GetSelectItemsByEmpresaAsync(int empresaId, CancellationToken cancellationToken)
        {
            if (empresaId <= 0)
            {
                return Response<List<SelectItemDto>>.Failure(MessageEmpresa.NOT_EXISTS);
            }

            var result = await _usuarioRepository.GetSelectByEmpresa(empresaId, cancellationToken);

            return Response<List<SelectItemDto>>.Success(result, MessageConstant.MESSAGE_QUERY_SUCCESS);
        }

        public async Task<Response<int>> UpdateAsync(UsuarioUpdateRequestDto request, CancellationToken cancellationToken)
        {
            var usuarioModificacion = _usuarioContextService.NombreCompleto;
            if (usuarioModificacion is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_UNAUTHORIZED);
            }

            if (request.Id == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_NOT_EXISTS);
            }

            bool existUsuario = await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.EmpresaId == request.EmpresaId && u.NumeroDocumento.Trim() == request.NumeroDocumento.Trim() && u.Id != request.Id);
            if (existUsuario)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_DOCUMENT);
            }

            bool existCorreo = await _unitOfWork.Repository<Usuario>().ExistAsync(u => u.EmpresaId == request.EmpresaId && u.Correo.Trim() == request.Correo.Trim() && u.Id != request.Id);
            if (existCorreo)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_EXIST_EMAIL);
            }

            var usuario = await _unitOfWork.Repository<Usuario>().FindByIdAsync(request.Id, cancellationToken);
            if (usuario is null)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            request.Adapt(usuario);
            usuario.Estado = (byte)(request.Estado ? 1 : 0);
            usuario.FechaModificacion = DateTime.Now;
            usuario.UsuarioModificacion = usuarioModificacion;
            usuario.UltimaValidacionLogin = null;
            usuario.IntentosFallidosLogin = 0;
            usuario.UltimaValidacionMFA = null;
            usuario.IntentosFallidosMFA = 0;

            var result = await _unitOfWork.Repository<Usuario>().UpdateAsync(usuario);
            if (result == 0)
            {
                return Response<int>.Failure(MessageConstant.MESSAGE_FAILED);
            }

            return Response<int>.Success(result, MessageConstant.MESSAGE_UPDATE_SUCCESS);
        }



        // Metodos privados
        private async Task<bool> EnviarCorreo(EmailBienvenidaDto email, CancellationToken cancellationToken)
        {
            var (subject, htmlBody) = await _htmlTemplateService.BienvenidaAsync(new List<TemplatePlaceholderDto>
            {
                new() { Marcador = "[USUARIO]", Valor = email.NombreUsuario },
                new() { Marcador = "[CODIGO]", Valor = email.Codigo },
                new() { Marcador = "[LOGIN]", Valor = email.Login }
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


    }
}
