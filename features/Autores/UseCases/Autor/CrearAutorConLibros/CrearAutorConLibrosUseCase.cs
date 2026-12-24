using MinimalNow.Common;
using MinimalNow.Database;
using MinimalNow.Features.Libros;
namespace MinimalNow.Features.Autores;

/// <summary>Guarda el autor y los libros en una sola operación.</summary>
public class CrearAutorConLibrosUseCase(ApplicationDbContext dbContext) : ICrearAutorConLibrosUseCase
{
  public async Task<Result<AutorConLibrosDto>> EjecutarAsync(CrearAutorConLibrosDto dto, CancellationToken cancellationToken = default)
  {
    var autor = dto.ToEntity();
    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();
    dbContext.Libros.AddRange(libros);
    await dbContext.SaveChangesAsync(cancellationToken);
    return autor.ToAutorConLibrosDto(libros);
  }
}
