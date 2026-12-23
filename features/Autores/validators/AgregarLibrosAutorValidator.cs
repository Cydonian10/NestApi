using FluentValidation;

namespace MinimalNow.Features.Autores;

/// <summary>Valida la colección de libros nuevos.</summary>
public class AgregarLibrosAutorValidator : AbstractValidator<AgregarLibrosAutorDto>
{
  public AgregarLibrosAutorValidator()
  {
    RuleFor(x => x.Libros).NotEmpty().WithMessage("Debe incluir al menos un libro.").OverridePropertyName("libros");
    RuleForEach(x => x.Libros).NotNull().SetValidator(new LibroNuevoValidator());
  }
}
