using FluentValidation;
using TsSecurity.Application.DTOs.Exportar;

namespace TsSecurity.Application.Validators.Exportar
{
    public class ExportarExcelRequestValidator : AbstractValidator<ExportarExcelRequestDto>
    {
        public ExportarExcelRequestValidator()
        {
            RuleFor(x => x.EmpresaId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.AplicacionId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");
        }
    }
}
