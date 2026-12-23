using FluentValidation;
namespace MinimalNow.Features.Autores;

/// <summary>Valida el autor y cada libro nuevo.</summary>
public class CrearAutorConLibrosValidator : AbstractValidator<CrearAutorConLibrosDto>
{
  public CrearAutorConLibrosValidator()
  {
    RuleFor(x => x.Nombre).Must(x => !string.IsNullOrWhiteSpace(x) && x.Trim().Length <= 200)
      .WithMessage("El nombre es obligatorio y debe tener como máximo 200 caracteres.").OverridePropertyName("nombre");
    RuleFor(x => x.CiudadOrigen).MaximumLength(100).OverridePropertyName("ciudadOrigen");
    RuleFor(x => x.PaisOrigen).MaximumLength(100).OverridePropertyName("paisOrigen");
    RuleFor(x => x.Libros).NotEmpty().WithMessage("Debe incluir al menos un libro.").OverridePropertyName("libros");
    RuleForEach(x => x.Libros).NotNull().SetValidator(new LibroNuevoValidator());
  }
}

/// <summary>Valida los datos de un libro nuevo.</summary>
public class LibroNuevoValidator : AbstractValidator<LibroNuevoDto>
{
  public LibroNuevoValidator()
  {
    RuleFor(x => x.Titulo).Must(x => !string.IsNullOrWhiteSpace(x) && x.Trim().Length <= 200)
      .WithMessage("El título es obligatorio y debe tener como máximo 200 caracteres.").OverridePropertyName("titulo");
    RuleFor(x => x.Isbn).MaximumLength(20).OverridePropertyName("isbn");
    RuleFor(x => x.AnioPublicacion).InclusiveBetween(1, 9999).OverridePropertyName("anioPublicacion");
  }
}
