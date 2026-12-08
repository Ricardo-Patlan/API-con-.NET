using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal.Models;

public class Socio
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int SocioId { get; set; }

    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column(TypeName = "varchar(100)")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column(TypeName = "varchar(20)")]
    public string Telefono { get; set; } = string.Empty;

    [Column(TypeName = "date")]
    public DateTime FechaRegistro { get; set; }

    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
