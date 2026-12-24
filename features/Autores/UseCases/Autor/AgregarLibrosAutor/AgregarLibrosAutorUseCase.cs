using MinimalNow.Common;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
using MinimalNow.Features.Libros;

namespace MinimalNow.Features.Autores;

/// <summary>Crea libros y los asocia a un autor existente.</summary>
public class AgregarLibrosAutorUseCase(ApplicationDbContext dbContext) : IAgregarLibrosAutorUseCase
{
  /// <inheritdoc />
  public async Task<Result<AutorConLibrosDto>> EjecutarAsync(int autorId, AgregarLibrosAutorDto dto, CancellationToken cancellationToken = default)
  {
    var autorSolicitado = dbContext.Autores.Where(x => x.Id == autorId);
    var autor = await autorSolicitado.FirstOrDefaultAsync(cancellationToken);
    if (autor is null)
      return AutorErrores.NoEncontrado;

    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();
    dbContext.Libros.AddRange(libros);

    try
    {
      await dbContext.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException)
    {
      // El autor pudo eliminarse entre la consulta y el guardado.
      if (!await autorSolicitado.AnyAsync(cancellationToken))
        return AutorErrores.NoEncontrado;

      throw;
    }

    return autor.ToAutorConLibrosDto(libros);
  }
}
