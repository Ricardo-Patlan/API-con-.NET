using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models;

public class Prestamo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PrestamoId { get; set; }

    public int LibroId { get; set; }

    public int SocioId { get; set; }

    [Column(TypeName = "date")]
    public DateTime FechaPrestamo { get; set; }

    [Column(TypeName = "date")]
    public DateTime FechaLimite { get; set; }

    public bool Devuelto { get; set; }

    [ForeignKey(nameof(LibroId))]
    public virtual Libro Libro { get; set; } = null!;

    [ForeignKey(nameof(SocioId))]
    public virtual Socio Socio { get; set; } = null!;
}
