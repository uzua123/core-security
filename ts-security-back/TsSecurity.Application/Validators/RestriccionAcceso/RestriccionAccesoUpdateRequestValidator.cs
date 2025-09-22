using FluentValidation;
using TsSecurity.Application.DTOs.RestriccionAcceso;

namespace TsSecurity.Application.Validators.RestriccionAcceso
{
    public class RestriccionAccesoUpdateRequestValidator : AbstractValidator<RestriccionAccesoUpdateRequestDto>
    {
        public RestriccionAccesoUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.UsuarioId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.TipoMotivoId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.FechaInicio)
                .NotEmpty().WithMessage("{PropertyName} es requerida.");

            RuleFor(x => x.FechaFin)
                .NotEmpty().WithMessage("{PropertyName} es requerida.")
                .GreaterThan(x => x.FechaInicio)
                .WithMessage("{PropertyName} debe ser mayor que la FechaInicio.");
        }
    }
}
