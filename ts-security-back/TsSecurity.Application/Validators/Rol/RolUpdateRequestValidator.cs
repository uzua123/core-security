using FluentValidation;
using TsSecurity.Application.DTOs.Rol;

namespace TsSecurity.Application.Validators.Rol
{
    public class RolUpdateRequestValidator : AbstractValidator<RolUpdateRequestDto>
    {
        public RolUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.EmpresaId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.Descripcion)
                .MaximumLength(255).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");
        }
    }
}
