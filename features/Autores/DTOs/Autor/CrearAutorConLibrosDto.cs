namespace MinimalNow.Features.Autores;

/// <summary>Datos de un autor y sus libros nuevos.</summary>
public class CrearAutorConLibrosDto : CrearAutorDto
{
  public required List<LibroNuevoDto> Libros { get; set; }
}

/// <summary>Datos de un libro nuevo asociado al autor.</summary>
public class LibroNuevoDto
{
  public required string Titulo { get; set; }
  public int? AnioPublicacion { get; set; }
  public string? Descripcion { get; set; }
  public string? Isbn { get; set; }
}
