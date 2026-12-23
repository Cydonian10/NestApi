using FluentValidation;

namespace MinimalNow.Features.Libros;

public static class LibroEnpoint
{
  public static RouteGroupBuilder MapLibrosEndpoints(this IEndpointRouteBuilder app)
  {
    var grupo = app.MapGroup("/libros").WithTags("Libros");

    grupo.MapGet("/", async (IListarLibrosUseCase caso, CancellationToken ct) =>
    {
      var libros = await caso.EjecutarAsync(ct);
      return Results.Ok(libros);
    })
    .WithName("ListarLibros");

    grupo.MapPost("/", async (
        CrearLibroDto dto,
        IValidator<CrearLibroDto> validator,
        ICrearLibroUseCase caso,
        CancellationToken ct
    ) =>
    {
      var validacion = await validator.ValidateAsync(dto, ct);
      if (!validacion.IsValid) return Results.ValidationProblem(validacion.ToDictionary());

      var libro = await caso.EjecutarAsync(dto, ct);

      return libro is null ? Results.ValidationProblem(new Dictionary<string, string[]> { ["autoresIds"] = ["Uno o más autores no existen."] }) : Results.Created((string?)null, libro);
    })
    .WithName("CrearLibro");

    return grupo;
  }
}
