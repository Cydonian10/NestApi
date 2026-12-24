using MinimalNow.Features.Libros;

namespace MinimalNow.Features.Autores;

/// <summary>Consulta los autores y los libros asociados.</summary>
public class ListarAutoresConLibrosUseCase(IAutorRepository autorRepository, ILibroRepository libroRepository) : IListarAutoresConLibrosUseCase
{
  /// <inheritdoc />
  public async Task<IReadOnlyList<AutorConLibrosDto>> EjecutarAsync(CancellationToken cancellationToken = default)
  {
    var autores = await autorRepository.GetAll(cancellationToken);
    var relaciones = await libroRepository.GetRelacionesAutores(cancellationToken);
    var librosPorAutor = relaciones.ToLookup(relacion => relacion.AutorId, relacion => relacion.Libro);
    return autores.Select(autor => autor.ToAutorConLibrosDto(librosPorAutor[autor.Id])).ToList();
  }
}
