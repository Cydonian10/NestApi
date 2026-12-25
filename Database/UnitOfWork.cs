using Microsoft.EntityFrameworkCore.Storage;

namespace MinimalNow.Database;

/// <summary>Coordina el guardado de cambios y las transacciones de la unidad de trabajo.</summary>
public interface IUnitOfWork
{
  /// <summary>Guarda los cambios pendientes en la base de datos.</summary>
  Task<int> Save(CancellationToken cancellationToken = default);

  /// <summary>Inicia una transacción que el consumidor debe confirmar o revertir y liberar.</summary>
  Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
{
  public Task<int> Save(CancellationToken cancellationToken = default)
  {
    return dbContext.SaveChangesAsync(cancellationToken);
  }

  public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
  {
    return dbContext.Database.BeginTransactionAsync(cancellationToken);
  }
}
