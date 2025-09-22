using FluentValidation;
using TsSecurity.Application.DTOs.Accion;

namespace TsSecurity.Application.Validators.Accion
{
    public class AccionUpdateRequestValidator : AbstractValidator<AccionUpdateRequestDto>
    {
        public AccionUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.TipoAccion)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");
        }
    }
}
