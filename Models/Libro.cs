using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models;

public class Libro
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int LibroId { get; set; }

    [MaxLength(150)]
    [Column(TypeName = "varchar(150)")]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(13)]
    [Column(TypeName = "varchar(13)")]
    public string Isbn { get; set; } = string.Empty;

    public int AnioPublicacion { get; set; }

    public int Paginas { get; set; }

    public int CategoriaId { get; set; }

    public int AutorId { get; set; }

    [ForeignKey(nameof(CategoriaId))]
    public virtual Categoria Categoria { get; set; } = null!;

    [ForeignKey(nameof(AutorId))]
    public virtual Autor Autor { get; set; } = null!;

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
