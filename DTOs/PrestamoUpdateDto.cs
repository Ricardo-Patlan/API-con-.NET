namespace ProyectoFinal.DTOs;

public class PrestamoUpdateDto
{
    public int LibroId { get; set; }
    public int SocioId { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public DateTime FechaLimite { get; set; }
    public bool Devuelto { get; set; }
}
