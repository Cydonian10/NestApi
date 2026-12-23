using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MinimalNow.Features.Libros;

public class LibroConfiguration : IEntityTypeConfiguration<LibroEntity>
{
  public void Configure(EntityTypeBuilder<LibroEntity> builder)
  {
    builder.ToTable("Libros");
    builder.HasKey(x => x.Id);
    builder.Property(x => x.Titulo).IsRequired().HasMaxLength(200);
    builder.Property(x => x.Isbn).HasMaxLength(20);
  }
}
