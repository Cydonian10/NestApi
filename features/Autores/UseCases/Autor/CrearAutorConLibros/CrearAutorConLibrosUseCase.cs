using MinimalNow.Common;
using MinimalNow.Database;
using MinimalNow.Features.Libros;
namespace MinimalNow.Features.Autores;

/// <summary>Guarda el autor y los libros en una sola operación.</summary>
public class CrearAutorConLibrosUseCase(IAutorRepository autorRepository, ILibroRepository libroRepository, IUnitOfWork unitOfWork) : ICrearAutorConLibrosUseCase
{
  public async Task<Result<AutorConLibrosDto>> EjecutarAsync(CrearAutorConLibrosDto dto, CancellationToken cancellationToken = default)
  {
    var autor = dto.ToEntity();
    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();

    await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

    try
    {
      await autorRepository.Add(autor);
      foreach (var libro in libros)
        await libroRepository.Add(libro);

      await unitOfWork.Save(cancellationToken);
      await transaction.CommitAsync(cancellationToken);
    }
    catch
    {
      await transaction.RollbackAsync(CancellationToken.None);
      throw;
    }

    return autor.ToAutorConLibrosDto(libros);
  }
}
