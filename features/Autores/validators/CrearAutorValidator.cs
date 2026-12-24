using FluentValidation;
using System.Globalization;

namespace MinimalNow.Features.Autores;

/// <summary>Reglas comunes de alta de autores.</summary>
public class CrearAutorValidator : AbstractValidator<CrearAutorDto>
{
  public CrearAutorValidator()
  {
    RuleFor(x => x.Nombre).Must(x => !string.IsNullOrWhiteSpace(x) && x.Length <= 200)
      .WithMessage("El nombre es obligatorio y debe tener como máximo 200 caracteres.").OverridePropertyName("nombre");
    RuleFor(x => x.FechaNacimiento)
      .Custom((fecha, contexto) =>
      {
        if (fecha is null)
          return;

        if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var nacimiento))
          contexto.AddFailure("fechaNacimiento", "La fecha de nacimiento debe ser válida y tener el formato yyyy-MM-dd.");
        else if (nacimiento > DateOnly.FromDateTime(DateTime.Today))
          contexto.AddFailure("fechaNacimiento", "La fecha de nacimiento no puede ser posterior a hoy.");
      });
    RuleFor(x => x.CiudadOrigen).MaximumLength(100).OverridePropertyName("ciudadOrigen");
    RuleFor(x => x.PaisOrigen).MaximumLength(100).OverridePropertyName("paisOrigen");
  }
}
