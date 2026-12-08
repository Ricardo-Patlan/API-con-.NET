using FluentValidation;
using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Validators;

public class PrestamoInsertValidator : AbstractValidator<PrestamoInsertDto>
{
    public PrestamoInsertValidator(IRepository<Libro> libros, IRepository<Socio> socios)
    {
        RuleFor(x => x.LibroId).Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El libro es obligatorio.")
            .MustAsync(async (id, _) => await libros.GetById(id) != null)
            .WithMessage("El libro indicado no existe.");
        RuleFor(x => x.SocioId).Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El socio es obligatorio.")
            .MustAsync(async (id, _) => await socios.GetById(id) != null)
            .WithMessage("El socio indicado no existe.");
        RuleFor(x => x.FechaPrestamo)
            .NotEmpty().WithMessage("La fecha del préstamo es obligatoria.");
        RuleFor(x => x.FechaLimite)
            .GreaterThan(x => x.FechaPrestamo).WithMessage("La fecha límite debe ser posterior a la fecha del préstamo.")
            .LessThanOrEqualTo(x => x.FechaPrestamo.AddDays(30)).WithMessage("El préstamo no puede durar más de 30 días.");
    }
}
