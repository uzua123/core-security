using FluentValidation;
using TsSecurity.Application.DTOs.Recurso;

namespace TsSecurity.Application.Validators.Recurso
{
    public class RecursoUpdateRequestValidator : AbstractValidator<RecursoUpdateRequestDto>
    {
        public RecursoUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.AplicacionId)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.Descripcion)
                .MaximumLength(255).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(x => x.TipoRecurso)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .GreaterThan(0).WithMessage("{PropertyName} debe ser mayor a cero.");

            RuleFor(x => x.EnlaceEnrutador)
                .MaximumLength(255).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");
        }
    }
}
