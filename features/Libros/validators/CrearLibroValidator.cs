using FluentValidation;

namespace MinimalNow.Features.Libros;

/// <summary>Valida los datos necesarios para crear un libro.</summary>
public class CrearLibroValidator : AbstractValidator<CrearLibroDto>
{
  public CrearLibroValidator()
  {
    RuleFor(x => x.Titulo)
      .Must(titulo => !string.IsNullOrWhiteSpace(titulo))
      .WithMessage("El título es obligatorio.")
      .Must(titulo => titulo is null || titulo.Trim().Length <= 200)
      .WithMessage("El título debe tener como máximo 200 caracteres.")
      .OverridePropertyName("titulo");

    RuleFor(x => x.Isbn).MaximumLength(20)
      .WithMessage("El ISBN debe tener como máximo 20 caracteres.")
      .OverridePropertyName("isbn");

    RuleFor(x => x.AnioPublicacion).InclusiveBetween(1, 9999)
      .WithMessage("El año debe estar entre 1 y 9999.")
      .OverridePropertyName("anioPublicacion");

    RuleFor(x => x.AutoresIds)
      .Must(ids => ids is not null && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count)
      .WithMessage("Los identificadores de autores deben ser positivos y no repetirse.")
      .OverridePropertyName("autoresIds");
  }
}
