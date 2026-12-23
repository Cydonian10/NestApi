using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
namespace MinimalNow.Features.Libros;

public class ListarLibrosUseCase(ApplicationDbContext dbContext) : IListarLibrosUseCase
{
  public async Task<IReadOnlyList<LibroDto>> EjecutarAsync(CancellationToken cancellationToken = default)
  {
    var libros = await dbContext.Libros.AsNoTracking().Include(x => x.LibrosAutores).ThenInclude(x => x.Autor)
      .OrderBy(x => x.Id).ToListAsync(cancellationToken);
    return libros.Select(x => x.ToDto()).ToList();
  }
}
