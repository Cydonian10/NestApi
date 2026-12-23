using MinimalNow.Common;
namespace MinimalNow.Features.Autores;

/// <summary>Define la creación de libros para un autor existente.</summary>
public interface IAgregarLibrosAutorUseCase
{
  Task<Result<AutorConLibrosDto, Error>> EjecutarAsync(int autorId, AgregarLibrosAutorDto dto, CancellationToken cancellationToken = default);
}
