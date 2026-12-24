using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace MinimalNow.Features.Libros;

/// <summary>Acceso a los libros registrados.</summary>
public class LibroRepository(ApplicationDbContext dbContext) : ILibroRepository
{
  /// <inheritdoc />
  public async Task<LibroEntity?> GetById(int id) => await dbContext.Libros.FindAsync(id);

  /// <inheritdoc />
  public async Task<IEnumerable<LibroEntity>> GetAll() => await dbContext.Libros.ToListAsync();

  public async Task<IReadOnlyList<LibroEntity>> GetAllConAutores(CancellationToken cancellationToken = default)
  {
    return await dbContext.Libros.AsNoTracking().Include(libro => libro.LibrosAutores)
      .ThenInclude(relacion => relacion.Autor).OrderBy(libro => libro.Id).ToListAsync(cancellationToken);
  }

  public async Task<IReadOnlyList<LibroAutorEntity>> GetRelacionesAutores(CancellationToken cancellationToken = default)
  {
    return await dbContext.LibrosAutores.AsNoTracking().Include(relacion => relacion.Libro)
      .OrderBy(relacion => relacion.LibroId).ToListAsync(cancellationToken);
  }

  /// <inheritdoc />
  public async Task Add(LibroEntity libro) => await dbContext.Libros.AddAsync(libro);

  /// <inheritdoc />
  public Task Update(LibroEntity libro)
  {
    dbContext.Libros.Update(libro);
    return Task.CompletedTask;
  }

  /// <inheritdoc />
  public async Task Delete(int id)
  {
    var libro = await GetById(id);
    if (libro != null)
      dbContext.Libros.Remove(libro);
  }
}
