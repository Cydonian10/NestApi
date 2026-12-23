namespace MinimalNow.Features.Autores;

/// <summary>Datos de un autor y sus libros.</summary>
public record AutorConLibrosDto(
  int Id,
  string Nombre,
  DateOnly? FechaNacimiento,
  int? Edad,
  string? CiudadOrigen,
  string? PaisOrigen,
  string? Biografia,
  IReadOnlyList<LibroDeAutorDto> Libros
);

/// <summary>Datos de un libro dentro de la respuesta de un autor.</summary>
public record LibroDeAutorDto(
  int Id,
  string Titulo,
  int? AnioPublicacion,
  string? Descripcion,
  string? Isbn
);
