using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <summary>Crea y guarda un autor.</summary>
public class CrearAutorUseCase(IAutorRepository autorRepository, IUnitOfWork unitOfWork) : ICrearAutorUseCase
{
  /// <summary>Guarda los datos de un autor y devuelve el resultado.</summary>
  public async Task<Result<AutorDto>> EjecutarAsync(CrearAutorDto dto, CancellationToken cancellationToken = default)
  {
    var autor = dto.ToEntity();
    await autorRepository.Add(autor);
    await unitOfWork.Save(cancellationToken);
    return autor.ToDto();
  }
}
