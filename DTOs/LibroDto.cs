namespace ProyectoFinal.DTOs;

public class LibroDto
{
    public int LibroId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int AnioPublicacion { get; set; }
    public int Paginas { get; set; }
    public int CategoriaId { get; set; }
    public int AutorId { get; set; }
}
