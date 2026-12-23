using MinimalNow.Common;
namespace MinimalNow.Features.Autores;

/// <summary>Define el caso de uso para crear un autor.</summary>
public interface ICrearAutorUseCase
{
  /// <summary>Recibe los datos de un autor y devuelve el autor creado.</summary>
  Task<Result<AutorDto, Error>> EjecutarAsync(CrearAutorDto dto, CancellationToken cancellationToken = default);
}
