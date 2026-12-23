using Microsoft.EntityFrameworkCore;
using MinimalNow.Features.Autores;

namespace MinimalNow.Database;

/// <summary>Contexto de acceso a los datos de la aplicación.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  /// <summary>Autores registrados.</summary>
  public DbSet<AutorEntity> Autores => Set<AutorEntity>();

  /// <inheritdoc />
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
  }
}
