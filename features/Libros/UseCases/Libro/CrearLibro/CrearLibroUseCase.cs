using FluentValidation;
using MinimalNow.Common;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
namespace MinimalNow.Features.Libros;

public class CrearLibroUseCase(ApplicationDbContext dbContext, IValidator<CrearLibroDto> validator) : ICrearLibroUseCase
{
  public async Task<Result<LibroDto, Error>> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default)
  {
    var validacion = await validator.ValidateAsync(dto, cancellationToken);
    if (!validacion.IsValid)
      return new Result<LibroDto, Error>.Failure(Error.Validacion(validacion));

    var autores = await dbContext.Autores.Where(a => dto.AutoresIds.Contains(a.Id)).ToListAsync(cancellationToken);
    if (autores.Count != dto.AutoresIds.Count) return new Result<LibroDto, Error>.Failure(LibroErrores.AutoresNoEncontrados);
    var libro = dto.ToEntity();
    foreach (var relacion in libro.LibrosAutores)
      relacion.Autor = autores.Single(a => a.Id == relacion.AutorId);
    dbContext.Libros.Add(libro);
    try
    {
      await dbContext.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException error) when (error.EsReferenciaAutor())
    {
      return new Result<LibroDto, Error>.Failure(LibroErrores.AutoresNoEncontrados);
    }
    return new Result<LibroDto, Error>.Success(libro.ToDto());
  }
}
