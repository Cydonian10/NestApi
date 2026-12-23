namespace MinimalNow.Features.Libros;

public class LibroEntity
{
  public int Id { get; set; }
  public required string Titulo { get; set; }
  public int? AnioPublicacion { get; set; }
  public string? Descripcion { get; set; }
  public string? Isbn { get; set; }
  public List<LibroAutorEntity> LibrosAutores { get; set; } = [];
}
