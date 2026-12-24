using FluentValidation;

namespace MinimalNow.Features.Autores;

/// <summary>Reglas comunes de alta de autores.</summary>
public class CrearAutorValidator : AbstractValidator<CrearAutorDto>
{
  public CrearAutorValidator()
  {
    RuleFor(x => x.Nombre).Must(x => !string.IsNullOrWhiteSpace(x) && x.Length <= 200)
      .WithMessage("El nombre es obligatorio y debe tener como máximo 200 caracteres.").OverridePropertyName("nombre");
    RuleFor(x => x.FechaNacimiento)
      .Must(fecha => fecha is null || fecha <= DateOnly.FromDateTime(DateTime.Today))
      .WithMessage("La fecha de nacimiento no puede ser posterior a hoy.")
      .OverridePropertyName("fechaNacimiento");
    RuleFor(x => x.CiudadOrigen).MaximumLength(100).OverridePropertyName("ciudadOrigen");
    RuleFor(x => x.PaisOrigen).MaximumLength(100).OverridePropertyName("paisOrigen");
  }
}
