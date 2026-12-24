using MinimalNow.Common;

namespace MinimalNow.Features.Autores;

/// <summary>Define la búsqueda de un autor por su identificador.</summary>
public interface IObtenerAutorPorIdUseCase
{
  /// <summary>Devuelve el autor solicitado o el error de recurso no encontrado.</summary>
  Task<Result<AutorDto>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default);
}
