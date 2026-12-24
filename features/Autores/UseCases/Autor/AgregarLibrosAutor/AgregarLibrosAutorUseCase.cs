using MinimalNow.Common;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;
using MinimalNow.Features.Libros;

namespace MinimalNow.Features.Autores;

/// <summary>Crea libros y los asocia a un autor existente.</summary>
public class AgregarLibrosAutorUseCase(IAutorRepository autorRepository, ILibroRepository libroRepository, IUnitOfWork unitOfWork) : IAgregarLibrosAutorUseCase
{
  /// <inheritdoc />
  public async Task<Result<AutorConLibrosDto>> EjecutarAsync(int autorId, AgregarLibrosAutorDto dto, CancellationToken cancellationToken = default)
  {
    var autor = await autorRepository.GetById(autorId, cancellationToken);

    if (autor is null)
      return AutorErrores.NoEncontrado;

    var libros = dto.Libros.Select(datos => datos.ToEntity(autor)).ToList();

    foreach (var libro in libros)
      await libroRepository.Add(libro);

    try
    {
      await unitOfWork.Save(cancellationToken);
    }
    catch (DbUpdateException)
    {
      // El autor pudo eliminarse entre la consulta y el guardado.
      if (!await autorRepository.Exists(autorId, cancellationToken))
        return AutorErrores.NoEncontrado;

      throw;
    }

    return autor.ToAutorConLibrosDto(libros);
  }
}
