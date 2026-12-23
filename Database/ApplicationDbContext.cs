using Microsoft.EntityFrameworkCore;
using MinimalNow.Features.Autores;
using MinimalNow.Features.Libros;

namespace MinimalNow.Database;

/// <summary>Contexto de acceso a los datos de la aplicación.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  /// <summary>Autores registrados.</summary>
  public DbSet<AutorEntity> Autores => Set<AutorEntity>();

  /// <summary>Libros registrados.</summary>
  public DbSet<LibroEntity> Libros => Set<LibroEntity>();

  /// <summary>Relaciones entre libros y autores.</summary>
  public DbSet<LibroAutorEntity> LibrosAutores => Set<LibroAutorEntity>();

  /// <inheritdoc />
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
  }
}
