using Microsoft.EntityFrameworkCore;
using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <inheritdoc />
public class EliminarAutorUseCase(IAutorRepository autorRepository, IUnitOfWork unitOfWork) : IEliminarAutorUseCase
{
  /// <inheritdoc />
  public async Task<Result<Unit>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default)
  {
    if (await autorRepository.TieneLibros(autorId, cancellationToken))
      return AutorErrores.TieneLibros;

    if (!await autorRepository.Delete(autorId, cancellationToken))
      return AutorErrores.NoEncontrado;

    try
    {
      await unitOfWork.Save(cancellationToken);
      return new Unit();
    }
    catch (DbUpdateConcurrencyException)
    {
      return AutorErrores.NoEncontrado;
    }
    catch (DbUpdateException)
    {
      // Otro proceso pudo asociar un libro después de la consulta.
      if (await autorRepository.TieneLibros(autorId, cancellationToken))
        return AutorErrores.TieneLibros;

      throw;
    }
  }
}
