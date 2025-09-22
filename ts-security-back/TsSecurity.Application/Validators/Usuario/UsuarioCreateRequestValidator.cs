using FluentValidation;
using TsSecurity.Application.DTOs.Usuario;

namespace TsSecurity.Application.Validators.Usuario
{
    public class UsuarioCreateRequestValidator : AbstractValidator<UsuarioCreateRequestDto>
    {
        public UsuarioCreateRequestValidator()
        {
            RuleFor(x => x.EmpresaId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.TipoDocumento)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.Nombres)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.ApellidoPaterno)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.ApellidoMaterno)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.NumeroDocumento)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(20).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.TipoMFA)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan((byte)0).WithMessage("{PropertyName} debe ser mayor a cero.")
                .When(x => x.UsarMFA);
        }
    }
}
