namespace MinimalNow.Features.Autores;

/// <summary>Conversiones entre los datos y la entidad de autor.</summary>
public static class AutorMapper
{
  /// <summary>Convierte los datos de creación en una entidad.</summary>
  public static AutorEntity ToEntity(this CrearAutorDto dto) => new()
  {
    Nombre = dto.Nombre,
    FechaNacimiento = dto.FechaNacimiento,
    CiudadOrigen = dto.CiudadOrigen,
    PaisOrigen = dto.PaisOrigen,
    Biografia = dto.Biografia
  };

  /// <summary>Convierte una entidad en el DTO de respuesta.</summary>
  public static AutorDto ToDto(this AutorEntity autor)
  {
    var hoy = DateOnly.FromDateTime(DateTime.Today);
    int? edad = null;
    if (autor.FechaNacimiento is { } nacimiento && nacimiento <= hoy)
    {
      edad = hoy.Year - nacimiento.Year;
      if (nacimiento.AddYears(edad.Value) > hoy)
        edad--;
    }

    return new AutorDto
    {
      Id = autor.Id,
      Nombre = autor.Nombre,
      FechaNacimiento = autor.FechaNacimiento,
      Edad = edad,
      CiudadOrigen = autor.CiudadOrigen,
      PaisOrigen = autor.PaisOrigen,
      Biografia = autor.Biografia
    };
  }
}
