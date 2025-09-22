using FluentValidation;
using TsSecurity.Application.DTOs.Aplicacion;

namespace TsSecurity.Application.Validators.Aplicacion
{
    public class AplicacionCreateRequestValidator : AbstractValidator<AplicacionCreateRequestDto>
    {
        public AplicacionCreateRequestValidator()
        {
            RuleFor(c => c.EmpresaId)
              .NotEmpty().WithMessage("{PropertyName} es requerido.")
              .GreaterThan(0).WithMessage("{PropertyName} debe ser un número mayor a cero.");

            RuleFor(c => c.Nombre)
                .NotEmpty().WithMessage("{PropertyName} es requerido.")
                .MaximumLength(100).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(c => c.Descripcion)
                .MaximumLength(255).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");

            RuleFor(c => c.Version)
               .MaximumLength(50).WithMessage("{PropertyName} no puede exceder de {MaxLength} caracteres.");


        }
    }
}
