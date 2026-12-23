using MinimalNow.Common;

namespace MinimalNow.Features.Autores;

public static class AutorErrores
{
    public static readonly Error NoEncontrado = new(
        "Autor.NoEncontrado", "No se encontró el autor.", TipoError.NoEncontrado);

    public static readonly Error TieneLibros = new(
        "Autor.TieneLibros", "El autor tiene libros asociados.", TipoError.Conflicto);
}
