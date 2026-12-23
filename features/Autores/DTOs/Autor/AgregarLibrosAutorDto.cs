namespace MinimalNow.Features.Autores;

/// <summary>Libros nuevos para un autor existente.</summary>
public class AgregarLibrosAutorDto
{
  public required List<LibroNuevoDto> Libros { get; set; }
}
