using Microsoft.EntityFrameworkCore;
using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <inheritdoc />
public class EliminarAutorUseCase(ApplicationDbContext dbContext) : IEliminarAutorUseCase
{
  /// <inheritdoc />
  public async Task<Result<Unit, Error>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default)
  {
    if (await dbContext.LibrosAutores.AnyAsync(x => x.AutorId == autorId, cancellationToken))
      return new Result<Unit, Error>.Failure(AutorErrores.TieneLibros);

    try
    {
      var filas = await dbContext.Autores.Where(x => x.Id == autorId).ExecuteDeleteAsync(cancellationToken);
      return filas == 0
        ? new Result<Unit, Error>.Failure(AutorErrores.NoEncontrado)
        : new Result<Unit, Error>.Success(new Unit());
    }
    catch (Exception error) when (error.EsReferenciaAutor())
    {
      // Otro proceso pudo asociar un libro después de la consulta.
      return new Result<Unit, Error>.Failure(AutorErrores.TieneLibros);
    }
  }
}
