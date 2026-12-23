using MinimalNow.Common;

namespace MinimalNow.Features.Libros;

public static class LibroErrores
{
    public static readonly Error AutoresNoEncontrados = new(
        "Libro.AutoresNoEncontrados", "Uno o más autores no existen.", TipoError.NoEncontrado);
}
