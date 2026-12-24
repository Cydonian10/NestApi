namespace MinimalNow.Features.Autores;

public interface IAutorRepository
{
  Task<AutorEntity?> GetById(int id, CancellationToken cancellationToken = default);
  Task<bool> Exists(int id, CancellationToken cancellationToken = default);
  Task<IEnumerable<AutorEntity>> GetAll(CancellationToken cancellationToken = default);
  Task<IReadOnlyList<AutorEntity>> GetByIds(IEnumerable<int> ids, CancellationToken cancellationToken = default);
  Task<int> CountByIds(IEnumerable<int> ids, CancellationToken cancellationToken = default);
  Task<bool> TieneLibros(int id, CancellationToken cancellationToken = default);
  Task Add(AutorEntity autor);
  Task Update(AutorEntity autor);
  Task<bool> Delete(int id, CancellationToken cancellationToken = default);
}
