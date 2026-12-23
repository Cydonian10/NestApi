namespace MinimalNow.Features.Libros;

public class CrearLibroDto
{
  public required string Titulo { get; set; }
  public int? AnioPublicacion { get; set; }
  public string? Descripcion { get; set; }
  public string? Isbn { get; set; }
  public List<int> AutoresIds { get; set; } = [];
}
