using MinimalNow.Common;
namespace MinimalNow.Features.Libros;
public interface ICrearLibroUseCase
{
  Task<Result<LibroDto, Error>> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default);
}
