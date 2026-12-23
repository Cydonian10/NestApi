using MinimalNow.Common;
namespace MinimalNow.Features.Autores;

/// <summary>Define la creación conjunta de un autor y sus libros.</summary>
public interface ICrearAutorConLibrosUseCase
{
  Task<Result<AutorConLibrosDto, Error>> EjecutarAsync(CrearAutorConLibrosDto dto, CancellationToken cancellationToken = default);
}
