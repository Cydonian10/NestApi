using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
using MinimalNow.Features.Libros;

namespace MinimalNow.Features.Autores;

/// <summary>Crea libros y los asocia a un autor existente.</summary>
public class AgregarLibrosAutorUseCase(ApplicationDbContext dbContext) : IAgregarLibrosAutorUseCase
{
  /// <inheritdoc />
  public async Task<AutorConLibrosDto?> EjecutarAsync(int autorId, AgregarLibrosAutorDto dto, CancellationToken cancellationToken = default)
  {
    var autor = await dbContext.Autores.FirstOrDefaultAsync(x => x.Id == autorId, cancellationToken);
    if (autor is null) return null;

    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();
    dbContext.Libros.AddRange(libros);
    await dbContext.SaveChangesAsync(cancellationToken);
    return autor.ToAutorConLibrosDto(libros);
  }
}
