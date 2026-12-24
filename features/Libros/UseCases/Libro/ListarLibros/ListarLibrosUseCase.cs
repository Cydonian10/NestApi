namespace MinimalNow.Features.Libros;

public class ListarLibrosUseCase(ILibroRepository libroRepository) : IListarLibrosUseCase
{
  public async Task<IReadOnlyList<LibroDto>> EjecutarAsync(CancellationToken cancellationToken = default)
  {
    var libros = await libroRepository.GetAllConAutores(cancellationToken);
    return libros.Select(x => x.ToDto()).ToList();
  }
}
