using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models;

public class Autor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AutorId { get; set; }

    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(60)]
    [Column(TypeName = "varchar(60)")]
    public string Nacionalidad { get; set; } = string.Empty;

    [Column(TypeName = "date")]
    public DateTime FechaNacimiento { get; set; }

    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
