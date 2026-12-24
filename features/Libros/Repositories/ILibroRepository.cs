namespace MinimalNow.Features.Libros;

public interface ILibroRepository
{
  Task<LibroEntity?> GetById(int id);
  Task<IEnumerable<LibroEntity>> GetAll();
  Task<IReadOnlyList<LibroEntity>> GetAllConAutores(CancellationToken cancellationToken = default);
  Task<IReadOnlyList<LibroAutorEntity>> GetRelacionesAutores(CancellationToken cancellationToken = default);
  Task Add(LibroEntity libro);
  Task Update(LibroEntity libro);
  Task Delete(int id);
}
