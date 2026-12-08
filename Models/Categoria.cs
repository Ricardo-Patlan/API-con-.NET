using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models;

public class Categoria
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CategoriaId { get; set; }

    [MaxLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(200)]
    [Column(TypeName = "varchar(200)")]
    public string Descripcion { get; set; } = string.Empty;

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
