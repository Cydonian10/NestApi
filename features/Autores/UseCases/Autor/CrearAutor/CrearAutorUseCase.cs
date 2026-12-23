using FluentValidation;
using MinimalNow.Common;
using MinimalNow.Database;

namespace MinimalNow.Features.Autores;

/// <summary>Crea y guarda un autor.</summary>
public class CrearAutorUseCase(ApplicationDbContext dbContext, IValidator<CrearAutorDto> validator) : ICrearAutorUseCase
{
  /// <summary>Guarda los datos de un autor y devuelve el resultado.</summary>
  public async Task<Result<AutorDto, Error>> EjecutarAsync(CrearAutorDto dto, CancellationToken cancellationToken = default)
  {
    var validacion = await validator.ValidateAsync(dto, cancellationToken);
    if (!validacion.IsValid)
      return new Result<AutorDto, Error>.Failure(Error.Validacion(validacion));

    var autor = dto.ToEntity();
    dbContext.Autores.Add(autor);
    await dbContext.SaveChangesAsync(cancellationToken);
    return new Result<AutorDto, Error>.Success(autor.ToDto());
  }
}
