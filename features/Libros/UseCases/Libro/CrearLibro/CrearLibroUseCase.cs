using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
namespace MinimalNow.Features.Libros;

public class CrearLibroUseCase(ApplicationDbContext dbContext) : ICrearLibroUseCase
{
  public async Task<LibroDto?> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default)
  {
    var autores = await dbContext.Autores.Where(a => dto.AutoresIds.Contains(a.Id)).ToListAsync(cancellationToken);
    if (autores.Count != dto.AutoresIds.Count) return null;
    var libro = dto.ToEntity();
    foreach (var relacion in libro.LibrosAutores)
      relacion.Autor = autores.Single(a => a.Id == relacion.AutorId);
    dbContext.Libros.Add(libro);
    await dbContext.SaveChangesAsync(cancellationToken);
    return libro.ToDto();
  }
}
