namespace MinimalNow.Features.Autores;

/// <summary>Representa a un autor.</summary>
public class AutorEntity
{
  /// <summary>Identificador del autor.</summary>
  public int Id { get; set; }

  /// <summary>Nombre completo o nombre por el que se conoce al autor.</summary>
  public required string Nombre { get; set; }

  /// <summary>Fecha de nacimiento, si se conoce.</summary>
  public DateOnly? FechaNacimiento { get; set; }

  /// <summary>Ciudad de origen, si se conoce.</summary>
  public string? CiudadOrigen { get; set; }

  /// <summary>País de origen, si se conoce.</summary>
  public string? PaisOrigen { get; set; }

  /// <summary>Breve descripción de la vida o trayectoria del autor.</summary>
  public string? Biografia { get; set; }
}
