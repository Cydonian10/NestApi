using FluentValidation;
using MinimalNow.Common;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
using MinimalNow.Features.Libros;

namespace MinimalNow.Features.Autores;

/// <summary>Crea libros y los asocia a un autor existente.</summary>
public class AgregarLibrosAutorUseCase(ApplicationDbContext dbContext, IValidator<AgregarLibrosAutorDto> validator) : IAgregarLibrosAutorUseCase
{
  /// <inheritdoc />
  public async Task<Result<AutorConLibrosDto, Error>> EjecutarAsync(int autorId, AgregarLibrosAutorDto dto, CancellationToken cancellationToken = default)
  {
    var validacion = await validator.ValidateAsync(dto, cancellationToken);
    if (!validacion.IsValid)
      return new Result<AutorConLibrosDto, Error>.Failure(Error.Validacion(validacion));

    var autor = await dbContext.Autores.FirstOrDefaultAsync(x => x.Id == autorId, cancellationToken);
    if (autor is null) return new Result<AutorConLibrosDto, Error>.Failure(AutorErrores.NoEncontrado);

    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();
    dbContext.Libros.AddRange(libros);
    try
    {
      await dbContext.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException error) when (error.EsReferenciaAutor())
    {
      return new Result<AutorConLibrosDto, Error>.Failure(AutorErrores.NoEncontrado);
    }
    return new Result<AutorConLibrosDto, Error>.Success(autor.ToAutorConLibrosDto(libros));
  }
}
