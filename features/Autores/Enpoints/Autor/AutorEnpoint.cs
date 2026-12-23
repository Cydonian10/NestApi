namespace MinimalNow.Features.Autores;

/// <summary>Registra las rutas relacionadas con autores.</summary>
public static class AutorEnpoint
{
  /// <summary>Agrega el grupo de endpoints de autores.</summary>
  public static RouteGroupBuilder MapAutoresEndpoints(this IEndpointRouteBuilder app)
  {
    var grupo = app.MapGroup("/autores")
        .WithTags("Autores");

    grupo.MapGet("/", async (IListarAutoresUseCase casoDeUso, CancellationToken cancellationToken) =>
        Results.Ok(await casoDeUso.EjecutarAsync(cancellationToken)))
        .WithName("ListarAutores");

    grupo.MapPost("/", async (CrearAutorDto dto, ICrearAutorUseCase casoDeUso, CancellationToken cancellationToken) =>
    {
      var autor = await casoDeUso.EjecutarAsync(dto, cancellationToken);
      return Results.Created((string?)null, autor);
    })
        .WithName("CrearAutor");

    return grupo;
  }
}
