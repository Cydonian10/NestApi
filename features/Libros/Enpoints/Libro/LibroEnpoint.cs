using MinimalNow.Common;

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
      CrearLibroDto dto, ICrearLibroUseCase caso, CancellationToken ct) =>
    {
      var resultado = await caso.EjecutarAsync(dto, ct);
      return resultado.ToHttpResult(valor => Results.Created((string?)null, valor));
    })
    .WithName("CrearLibro")
    .Produces<LibroDto>(StatusCodes.Status201Created)
    .ProducesValidationProblem()
    .ProducesProblem(StatusCodes.Status404NotFound);

    return grupo;
  }
}
