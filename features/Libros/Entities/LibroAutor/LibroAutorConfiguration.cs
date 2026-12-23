using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MinimalNow.Features.Libros;

public class LibroAutorConfiguration : IEntityTypeConfiguration<LibroAutorEntity>
{
  public void Configure(EntityTypeBuilder<LibroAutorEntity> builder)
  {
    builder.ToTable("LibrosAutores");
    builder.HasKey(x => new { x.LibroId, x.AutorId });
    builder.HasOne(x => x.Libro).WithMany(x => x.LibrosAutores).HasForeignKey(x => x.LibroId).OnDelete(DeleteBehavior.Cascade);
    builder.HasOne(x => x.Autor).WithMany().HasForeignKey(x => x.AutorId).OnDelete(DeleteBehavior.Restrict);
  }
}
