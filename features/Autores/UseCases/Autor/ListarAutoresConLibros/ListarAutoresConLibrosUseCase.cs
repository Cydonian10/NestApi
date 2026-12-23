using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <summary>Consulta los autores y los libros asociados.</summary>
public class ListarAutoresConLibrosUseCase(ApplicationDbContext dbContext) : IListarAutoresConLibrosUseCase
{
  /// <inheritdoc />
  public async Task<IReadOnlyList<AutorConLibrosDto>> EjecutarAsync(CancellationToken cancellationToken = default)
  {
    var autores = await dbContext.Autores.AsNoTracking().OrderBy(autor => autor.Id).ToListAsync(cancellationToken);
    var relaciones = await dbContext.LibrosAutores.AsNoTracking().Include(relacion => relacion.Libro)
      .OrderBy(relacion => relacion.LibroId).ToListAsync(cancellationToken);
    var librosPorAutor = relaciones.ToLookup(relacion => relacion.AutorId, relacion => relacion.Libro);
    return autores.Select(autor => autor.ToAutorConLibrosDto(librosPorAutor[autor.Id])).ToList();
  }
}
