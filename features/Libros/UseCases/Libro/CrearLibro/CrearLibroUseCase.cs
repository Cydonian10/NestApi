using MinimalNow.Common;
using MinimalNow.Features.Autores;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace MinimalNow.Features.Libros;

public class CrearLibroUseCase(IAutorRepository autorRepository, ILibroRepository libroRepository, IUnitOfWork unitOfWork) : ICrearLibroUseCase
{
  public async Task<Result<LibroDto>> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default)
  {
    var autores = await autorRepository.GetByIds(dto.AutoresIds, cancellationToken);
    if (autores.Count != dto.AutoresIds.Count)
      return LibroErrores.AutoresNoEncontrados;

    var libro = dto.ToEntity();
    foreach (var relacion in libro.LibrosAutores)
      relacion.Autor = autores.Single(a => a.Id == relacion.AutorId);
    await libroRepository.Add(libro);

    try
    {
      await unitOfWork.Save(cancellationToken);
    }
    catch (DbUpdateException)
    {
      // Un autor pudo eliminarse entre la consulta y el guardado.
      if (await autorRepository.CountByIds(dto.AutoresIds, cancellationToken) != dto.AutoresIds.Count)
        return LibroErrores.AutoresNoEncontrados;

      throw;
    }

    return libro.ToDto();
  }
}
