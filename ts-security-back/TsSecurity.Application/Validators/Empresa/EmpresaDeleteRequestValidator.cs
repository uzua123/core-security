using FluentValidation;
using TsSecurity.Application.DTOs.Empresa;

namespace TsSecurity.Application.Validators.Empresa
{
    public class EmpresaDeleteRequestValidator : AbstractValidator<EmpresaDeleteRequestDto>
    {
        public EmpresaDeleteRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("El identificador debe ser mayor a cero.");
        }
    }
}
