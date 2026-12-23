using MinimalNow.Features.Autores;
namespace MinimalNow.Features.Libros;

public static class LibroMapper
{
  /// <summary>Convierte los datos de un libro nuevo y lo vincula con su autor.</summary>
  public static LibroEntity ToEntity(this LibroNuevoDto dto, AutorEntity autor) => new()
  {
    Titulo = dto.Titulo.Trim(),
    AnioPublicacion = dto.AnioPublicacion,
    Descripcion = dto.Descripcion,
    Isbn = dto.Isbn,
    LibrosAutores = [new LibroAutorEntity { Autor = autor }]
  };

  public static LibroEntity ToEntity(this CrearLibroDto dto) => new()
  {
    Titulo = dto.Titulo.Trim(),
    AnioPublicacion = dto.AnioPublicacion,
    Descripcion = dto.Descripcion,
    Isbn = dto.Isbn,
    LibrosAutores = dto.AutoresIds.Select(id => new LibroAutorEntity { AutorId = id }).ToList()
  };

  public static LibroDto ToDto(this LibroEntity libro) => new()
  {
    Id = libro.Id,
    Titulo = libro.Titulo,
    AnioPublicacion = libro.AnioPublicacion,
    Descripcion = libro.Descripcion,
    Isbn = libro.Isbn,
    Autores = libro.LibrosAutores.OrderBy(x => x.AutorId).Select(x => x.Autor.ToDto()).ToList()
  };
}
