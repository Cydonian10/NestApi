using Microsoft.EntityFrameworkCore;
using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <summary>Consulta un autor por su identificador.</summary>
public class ObtenerAutorPorIdUseCase(ApplicationDbContext dbContext) : IObtenerAutorPorIdUseCase
{
  /// <inheritdoc />
  public async Task<Result<AutorDto>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default)
  {
    var autor = await dbContext.Autores.AsNoTracking()
      .FirstOrDefaultAsync(autor => autor.Id == autorId, cancellationToken);

    if (autor is null)
      return AutorErrores.NoEncontrado;

    return autor.ToDto();
  }
}
