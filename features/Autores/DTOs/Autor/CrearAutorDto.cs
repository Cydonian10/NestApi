namespace MinimalNow.Features.Autores;

/// <summary>Datos necesarios para crear un autor.</summary>
public class CrearAutorDto
{
  /// <summary>Nombre completo o nombre por el que se conoce al autor.</summary>
  public required string Nombre { get; set; }

  /// <summary>Fecha de nacimiento en formato yyyy-MM-dd, si se conoce.</summary>
  public string? FechaNacimiento { get; set; }

  /// <summary>Ciudad de origen, si se conoce.</summary>
  public string? CiudadOrigen { get; set; }

  /// <summary>País de origen, si se conoce.</summary>
  public string? PaisOrigen { get; set; }

  /// <summary>Breve descripción de la vida o trayectoria del autor.</summary>
  public string? Biografia { get; set; }
}
