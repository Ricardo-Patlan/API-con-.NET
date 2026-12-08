using FluentValidation;
using ProyectoFinal.DTOs;

namespace ProyectoFinal.Validators;

public class AutorInsertValidator : AbstractValidator<AutorInsertDto>
{
    public AutorInsertValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del autor es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede tener más de 100 caracteres.");
        RuleFor(x => x.Nacionalidad)
            .NotEmpty().WithMessage("La nacionalidad es obligatoria.")
            .MaximumLength(60).WithMessage("La nacionalidad no puede tener más de 60 caracteres.");
        RuleFor(x => x.FechaNacimiento)
            .NotEmpty().WithMessage("La fecha de nacimiento es obligatoria.")
            .LessThan(DateTime.Today).WithMessage("La fecha de nacimiento no puede ser futura.");
    }
}
