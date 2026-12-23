namespace MinimalNow.Features.Libros;
public interface IListarLibrosUseCase
{
  Task<IReadOnlyList<LibroDto>> EjecutarAsync(CancellationToken cancellationToken = default);
}
