using FluentValidation;
using TsSecurity.Application.DTOs.Importacion;

namespace TsSecurity.Application.Validators.Importar
{
    public class ImportarExcelRequestValidator : AbstractValidator<ImportarExcelRequestDto>
    {
        public ImportarExcelRequestValidator()
        {
            RuleFor(x => x.EmpresaId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.AplicacionId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.Archivo)
                .NotNull().WithMessage("{PropertyName} es requerido.")
                .Must(file => file.Length > 0).WithMessage("{PropertyName} no puede estar vacío.");
        }
    }
}
