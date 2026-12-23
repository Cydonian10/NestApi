using MinimalNow.Common;

namespace MinimalNow.Features.Autores;

/// <summary>Elimina un autor sin libros asociados.</summary>
public interface IEliminarAutorUseCase
{
  Task<Result<Unit, Error>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default);
}
