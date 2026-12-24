using MinimalNow.Common;

namespace MinimalNow.Features.Autores;

/// <summary>Consulta un autor por su identificador.</summary>
public class ObtenerAutorPorIdUseCase(IAutorRepository autorRepository) : IObtenerAutorPorIdUseCase
{
  /// <inheritdoc />
  public async Task<Result<AutorDto>> EjecutarAsync(int autorId, CancellationToken cancellationToken = default)
  {
    var autor = await autorRepository.GetById(autorId, cancellationToken);

    if (autor is null)
      return AutorErrores.NoEncontrado;

    return autor.ToDto();
  }
}
