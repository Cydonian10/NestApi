using MinimalNow.Features.Autores;
namespace MinimalNow.Features.Libros;

public class LibroAutorEntity
{
  public int LibroId { get; set; }
  public LibroEntity Libro { get; set; } = null!;
  public int AutorId { get; set; }
  public AutorEntity Autor { get; set; } = null!;
}
