using FluentValidation;
using ProyectoFinal.DTOs;

namespace ProyectoFinal.Validators;

public class SocioUpdateValidator : AbstractValidator<SocioUpdateDto>
{
    public SocioUpdateValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del socio es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede tener más de 100 caracteres.");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.")
            .MaximumLength(100).WithMessage("El correo no puede tener más de 100 caracteres.");
        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .Length(10, 20).WithMessage("El teléfono debe tener entre 10 y 20 caracteres.");
        RuleFor(x => x.FechaRegistro)
            .NotEmpty().WithMessage("La fecha de registro es obligatoria.");
    }
}
