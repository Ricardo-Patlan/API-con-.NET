namespace ProyectoFinal.DTOs;

public class AutorDto
{
    public int AutorId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Nacionalidad { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
}
