namespace MinimalNow.Features.Autores;

/// <summary>Define la consulta de autores con sus libros.</summary>
public interface IListarAutoresConLibrosUseCase
{
  Task<IReadOnlyList<AutorConLibrosDto>> EjecutarAsync(CancellationToken cancellationToken = default);
}
