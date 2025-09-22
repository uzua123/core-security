using FluentValidation;
using TsSecurity.Application.DTOs.UsuarioRol;

namespace TsSecurity.Application.Validators.UsuarioRol
{
    public class UsuarioRolUpdateRequestValidator : AbstractValidator<UsuarioRolUpdateRequestDto>
    {
        public UsuarioRolUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.RolId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.FechaInicio)
                .NotEmpty().WithMessage("{PropertyName} es requerida.");

            RuleFor(x => x.FechaExpiracion)
                .Must((dto, expiracion) => !expiracion.HasValue || expiracion > dto.FechaInicio)
                .WithMessage("{PropertyName} debe ser mayor que la FechaInicio.");
        }
    }
}
