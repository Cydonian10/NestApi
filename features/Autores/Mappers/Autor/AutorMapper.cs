using MinimalNow.Features.Libros;
using System.Globalization;

namespace MinimalNow.Features.Autores;

/// <summary>Conversiones entre los datos y la entidad de autor.</summary>
public static class AutorMapper
{
  /// <summary>Convierte un autor y sus libros cargados en un DTO de respuesta.</summary>
  public static AutorConLibrosDto ToAutorConLibrosDto(this AutorEntity autor, IEnumerable<LibroEntity> libros)
  {
    var datos = autor.ToDto();
    return new AutorConLibrosDto(
      datos.Id, datos.Nombre, datos.FechaNacimiento, datos.Edad,
      datos.CiudadOrigen, datos.PaisOrigen, datos.Biografia,
      libros.Select(libro => new LibroDeAutorDto(
        libro.Id, libro.Titulo, libro.AnioPublicacion, libro.Descripcion, libro.Isbn)).ToList());
  }

  /// <summary>Convierte los datos de creación en una entidad.</summary>
  public static AutorEntity ToEntity(this CrearAutorDto dto) => new()
  {
    Nombre = dto.Nombre,
    FechaNacimiento = dto.FechaNacimiento is null
      ? null
      : DateOnly.ParseExact(dto.FechaNacimiento, "yyyy-MM-dd", CultureInfo.InvariantCulture),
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
