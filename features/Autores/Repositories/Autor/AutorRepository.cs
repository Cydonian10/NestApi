using MinimalNow.Database;
using Microsoft.EntityFrameworkCore;

namespace MinimalNow.Features.Autores;

public class AutorRepository(ApplicationDbContext dbContext) : IAutorRepository
{
  public async Task<AutorEntity?> GetById(int id, CancellationToken cancellationToken = default)
  {
    return await dbContext.Autores.FindAsync([id], cancellationToken);
  }

  public Task<bool> Exists(int id, CancellationToken cancellationToken = default)
  {
    return dbContext.Autores.AnyAsync(autor => autor.Id == id, cancellationToken);
  }

  public async Task<IEnumerable<AutorEntity>> GetAll(CancellationToken cancellationToken = default)
  {
    return await dbContext.Autores.AsNoTracking().OrderBy(autor => autor.Id).ToListAsync(cancellationToken);
  }

  public async Task<IReadOnlyList<AutorEntity>> GetByIds(IEnumerable<int> ids, CancellationToken cancellationToken = default)
  {
    return await dbContext.Autores.Where(autor => ids.Contains(autor.Id)).ToListAsync(cancellationToken);
  }

  public Task<int> CountByIds(IEnumerable<int> ids, CancellationToken cancellationToken = default)
  {
    return dbContext.Autores.CountAsync(autor => ids.Contains(autor.Id), cancellationToken);
  }

  public Task<bool> TieneLibros(int id, CancellationToken cancellationToken = default)
  {
    return dbContext.LibrosAutores.AnyAsync(relacion => relacion.AutorId == id, cancellationToken);
  }

  public async Task Add(AutorEntity autor)
  {
    await dbContext.Autores.AddAsync(autor);
  }

  public Task Update(AutorEntity autor)
  {
    dbContext.Autores.Update(autor);
    return Task.CompletedTask;
  }

  public async Task<bool> Delete(int id, CancellationToken cancellationToken = default)
  {
    var autor = await GetById(id, cancellationToken);
    if (autor is null)
      return false;

    dbContext.Autores.Remove(autor);
    return true;
  }
}
