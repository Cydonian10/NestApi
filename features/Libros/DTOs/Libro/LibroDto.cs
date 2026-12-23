using MinimalNow.Features.Autores;
namespace MinimalNow.Features.Libros;

public class LibroDto
{
  public int Id { get; init; }
  public required string Titulo { get; init; }
  public int? AnioPublicacion { get; init; }
  public string? Descripcion { get; init; }
  public string? Isbn { get; init; }
  public IReadOnlyList<AutorDto> Autores { get; init; } = [];
}
