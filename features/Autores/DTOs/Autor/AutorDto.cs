namespace MinimalNow.Features.Autores;

/// <summary>Datos de un autor para devolver en una respuesta.</summary>
public class AutorDto
{
  /// <summary>Identificador del autor.</summary>
  public int Id { get; init; }
  /// <summary>Nombre del autor.</summary>
  public required string Nombre { get; init; }
  /// <summary>Fecha de nacimiento, si se conoce.</summary>
  public DateOnly? FechaNacimiento { get; init; }
  /// <summary>Edad en años cumplidos, si se conoce la fecha de nacimiento.</summary>
  public int? Edad { get; init; }
  /// <summary>Ciudad de origen, si se conoce.</summary>
  public string? CiudadOrigen { get; init; }
  /// <summary>País de origen, si se conoce.</summary>
  public string? PaisOrigen { get; init; }
  /// <summary>Biografía, si se conoce.</summary>
  public string? Biografia { get; init; }
}
