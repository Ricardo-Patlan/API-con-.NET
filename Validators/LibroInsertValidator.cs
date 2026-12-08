using FluentValidation;
using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;

namespace ProyectoFinal.Validators;

public class LibroInsertValidator : AbstractValidator<LibroInsertDto>
{
    public LibroInsertValidator(IRepository<Categoria> categorias, IRepository<Autor> autores)
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(150).WithMessage("El título no puede tener más de 150 caracteres.");
        RuleFor(x => x.Isbn)
            .NotEmpty().WithMessage("El ISBN es obligatorio.")
            .Length(10, 13).WithMessage("El ISBN debe tener entre 10 y 13 caracteres.");
        RuleFor(x => x.AnioPublicacion)
            .InclusiveBetween(1450, DateTime.Today.Year).WithMessage("El año de publicación no es válido.");
        RuleFor(x => x.Paginas)
            .InclusiveBetween(1, 5000).WithMessage("Las páginas deben estar entre 1 y 5000.");
        RuleFor(x => x.CategoriaId).Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("La categoría es obligatoria.")
            .MustAsync(async (id, _) => await categorias.GetById(id) != null)
            .WithMessage("La categoría indicada no existe.");
        RuleFor(x => x.AutorId).Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El autor es obligatorio.")
            .MustAsync(async (id, _) => await autores.GetById(id) != null)
            .WithMessage("El autor indicado no existe.");
    }
}
