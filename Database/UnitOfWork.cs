namespace MinimalNow.Database;

/// <summary>Confirma los cambios pendientes en la unidad de trabajo.</summary>
public interface IUnitOfWork
{
  Task<int> Save(CancellationToken cancellationToken = default);
}

public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
{
  public Task<int> Save(CancellationToken cancellationToken = default)
  {
    return dbContext.SaveChangesAsync(cancellationToken);
  }
}
