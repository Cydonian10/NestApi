using MinimalNow.Common;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace MinimalNow.Features.Libros;

public class CrearLibroUseCase(ApplicationDbContext dbContext) : ICrearLibroUseCase
{
  public async Task<Result<LibroDto>> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default)
  {
    var autoresSolicitados = dbContext.Autores.Where(a => dto.AutoresIds.Contains(a.Id));
    var autores = await autoresSolicitados.ToListAsync(cancellationToken);
    if (autores.Count != dto.AutoresIds.Count)
      return LibroErrores.AutoresNoEncontrados;

    var libro = dto.ToEntity();
    foreach (var relacion in libro.LibrosAutores)
      relacion.Autor = autores.Single(a => a.Id == relacion.AutorId);
    dbContext.Libros.Add(libro);

    try
    {
      await dbContext.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException)
    {
      // Un autor pudo eliminarse entre la consulta y el guardado.
      if (await autoresSolicitados.CountAsync(cancellationToken) != dto.AutoresIds.Count)
        return LibroErrores.AutoresNoEncontrados;

      throw;
    }

    return libro.ToDto();
  }
}
