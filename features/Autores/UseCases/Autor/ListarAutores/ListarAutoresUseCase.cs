using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <summary>Consulta los autores registrados.</summary>
public class ListarAutoresUseCase(ApplicationDbContext dbContext) : IListarAutoresUseCase
{
  /// <inheritdoc />
  public async Task<IReadOnlyList<AutorDto>> EjecutarAsync(CancellationToken cancellationToken = default)
  {
    var autores = await dbContext.Autores.AsNoTracking()
      .OrderBy(autor => autor.Id)
      .ToListAsync(cancellationToken);

    return autores.Select(autor => autor.ToDto()).ToList();
  }
}
