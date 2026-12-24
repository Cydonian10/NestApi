using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <inheritdoc />
public class EliminarAutorUseCase(ApplicationDbContext dbContext) : IEliminarAutorUseCase
{
  /// <inheritdoc />
  public async Task<Result<Unit>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default)
  {
    var librosDelAutor = dbContext.LibrosAutores.Where(x => x.AutorId == autorId);
    if (await librosDelAutor.AnyAsync(cancellationToken))
      return AutorErrores.TieneLibros;

    try
    {
      var filas = await dbContext.Autores.Where(x => x.Id == autorId).ExecuteDeleteAsync(cancellationToken);
      return filas == 0
        ? AutorErrores.NoEncontrado
        : new Unit();
    }
    catch (DbException)
    {
      // Otro proceso pudo asociar un libro después de la consulta.
      if (await librosDelAutor.AnyAsync(cancellationToken))
        return AutorErrores.TieneLibros;

      throw;
    }
  }
}
