using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <summary>Crea y guarda un autor.</summary>
public class CrearAutorUseCase(ApplicationDbContext dbContext) : ICrearAutorUseCase
{
  /// <summary>Guarda los datos de un autor y devuelve el resultado.</summary>
  public async Task<Result<AutorDto>> EjecutarAsync(CrearAutorDto dto, CancellationToken cancellationToken = default)
  {
    var autor = dto.ToEntity();
    dbContext.Autores.Add(autor);
    await dbContext.SaveChangesAsync(cancellationToken);
    return autor.ToDto();
  }
}
