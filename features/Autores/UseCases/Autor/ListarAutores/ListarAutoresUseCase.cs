
namespace MinimalNow.Features.Autores;

/// <summary>Consulta los autores registrados.</summary>
public class ListarAutoresUseCase(IAutorRepository autorRepository) : IListarAutoresUseCase
{
  /// <inheritdoc />
  public async Task<IReadOnlyList<AutorDto>> EjecutarAsync(CancellationToken cancellationToken = default)
  {
    var autores = await autorRepository.GetAll(cancellationToken);

    return autores.Select(autor => autor.ToDto()).ToList();
  }
}
