using FluentValidation;
using TsSecurity.Application.DTOs.Empresa;

namespace TsSecurity.Application.Validators.Empresa
{
    public class EmpresaUpdateRequestValidator : AbstractValidator<EmpresaUpdateRequestDto>
    {
        public EmpresaUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.RazonSocial)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(255).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");
        }
    }
}
