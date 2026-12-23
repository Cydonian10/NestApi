namespace MinimalNow.Features.Libros;
public interface ICrearLibroUseCase
{
  Task<LibroDto?> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default);
}
