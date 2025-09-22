using FluentValidation;
using TsSecurity.Application.DTOs.Usuario;

namespace TsSecurity.Application.Validators.Usuario
{
    public class UsuarioUpdateRequestValidator : AbstractValidator<UsuarioUpdateRequestDto>
    {
        public UsuarioUpdateRequestValidator()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser un número mayor a cero.");

            RuleFor(c => c.EmpresaId)
               .NotEmpty().WithMessage("{PropertyName} es requerido.")
               .GreaterThan(0).WithMessage("{PropertyName} debe ser un número mayor a cero.");

            RuleFor(c => c.TipoDocumento)
              .NotEmpty().WithMessage("{PropertyName} es requerido.")
              .GreaterThan(0).WithMessage("{PropertyName} debe ser un número mayor a cero.");

            RuleFor(c => c.Nombres)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(c => c.ApellidoPaterno)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(c => c.ApellidoMaterno)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(c => c.NumeroDocumento)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(20).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            //RuleFor(c => c.Correo)
            //    .NotEmpty().WithMessage("{PropertyName} es requerido.")
            //    .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(c => c.TipoMFA)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan((byte)0).WithMessage("{PropertyName} debe ser un número mayor a cero.")
                .When(c => c.UsarMFA);


        }
    }
}
