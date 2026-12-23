using FluentValidation;
using MinimalNow.Common;
using MinimalNow.Database;
using MinimalNow.Features.Libros;
namespace MinimalNow.Features.Autores;

/// <summary>Guarda el autor y los libros en una sola operación.</summary>
public class CrearAutorConLibrosUseCase(ApplicationDbContext dbContext, IValidator<CrearAutorConLibrosDto> validator) : ICrearAutorConLibrosUseCase
{
  public async Task<Result<AutorConLibrosDto, Error>> EjecutarAsync(CrearAutorConLibrosDto dto, CancellationToken cancellationToken = default)
  {
    var validacion = await validator.ValidateAsync(dto, cancellationToken);
    if (!validacion.IsValid)
      return new Result<AutorConLibrosDto, Error>.Failure(Error.Validacion(validacion));

    var autor = dto.ToEntity();
    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();
    dbContext.Libros.AddRange(libros);
    await dbContext.SaveChangesAsync(cancellationToken);
    return new Result<AutorConLibrosDto, Error>.Success(autor.ToAutorConLibrosDto(libros));
  }
}
