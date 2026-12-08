using FluentValidation;
using ProyectoFinal.DTOs;

namespace ProyectoFinal.Validators;

public class CategoriaInsertValidator : AbstractValidator<CategoriaInsertDto>
{
    public CategoriaInsertValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(50).WithMessage("El nombre no puede tener más de 50 caracteres.");
        RuleFor(x => x.Descripcion)
            .MaximumLength(200).WithMessage("La descripción no puede tener más de 200 caracteres.");
    }
}
