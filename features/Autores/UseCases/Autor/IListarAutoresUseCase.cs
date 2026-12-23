namespace MinimalNow.Features.Autores;

/// <summary>Define el caso de uso para listar autores.</summary>
public interface IListarAutoresUseCase
{
  /// <summary>Devuelve los autores registrados.</summary>
  Task<IReadOnlyList<AutorDto>> EjecutarAsync(CancellationToken cancellationToken = default);
}
