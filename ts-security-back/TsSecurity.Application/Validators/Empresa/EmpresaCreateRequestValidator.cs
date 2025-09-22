using FluentValidation;
using TsSecurity.Application.DTOs.Empresa;

namespace TsSecurity.Application.Validators.Empresa
{
    public class EmpresaCreateRequestValidator : AbstractValidator<EmpresaCreateRequestDto>
    {
        public EmpresaCreateRequestValidator()
        {
            RuleFor(c => c.RazonSocial)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(255).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

        }
    }
}
