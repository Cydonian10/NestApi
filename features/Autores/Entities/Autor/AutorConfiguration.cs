using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MinimalNow.Features.Autores;

/// <summary>Configuración de persistencia de los autores.</summary>
public class AutorConfiguration : IEntityTypeConfiguration<AutorEntity>
{
  /// <inheritdoc />
  public void Configure(EntityTypeBuilder<AutorEntity> builder)
  {
    builder.ToTable("Autores");
    builder.HasKey(autor => autor.Id);
    builder.Property(autor => autor.Nombre).IsRequired().HasMaxLength(200);
    builder.Property(autor => autor.CiudadOrigen).HasMaxLength(100);
    builder.Property(autor => autor.PaisOrigen).HasMaxLength(100);
  }
}
