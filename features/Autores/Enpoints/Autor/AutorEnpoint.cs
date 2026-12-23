using FluentValidation;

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

    grupo.MapGet("/con-libros", async (IListarAutoresConLibrosUseCase casoDeUso, CancellationToken cancellationToken) =>
        Results.Ok(await casoDeUso.EjecutarAsync(cancellationToken)))
        .WithName("ListarAutoresConLibros");

    grupo.MapPost("/", async (CrearAutorDto dto, ICrearAutorUseCase casoDeUso, CancellationToken cancellationToken) =>
    {
      var autor = await casoDeUso.EjecutarAsync(dto, cancellationToken);
      return Results.Created((string?)null, autor);
    })
        .WithName("CrearAutor");

    grupo.MapPost("/con-libros", async (CrearAutorConLibrosDto dto, IValidator<CrearAutorConLibrosDto> validator, ICrearAutorConLibrosUseCase casoDeUso, CancellationToken cancellationToken) =>
    {
      var validacion = await validator.ValidateAsync(dto, cancellationToken);
      if (!validacion.IsValid) return Results.ValidationProblem(validacion.ToDictionary());
      var resultado = await casoDeUso.EjecutarAsync(dto, cancellationToken);
      return Results.Created((string?)null, resultado);
    }).WithName("CrearAutorConLibros");

    grupo.MapPost("/{autorId:int}/libros", async (int autorId, AgregarLibrosAutorDto dto, IValidator<AgregarLibrosAutorDto> validator, IAgregarLibrosAutorUseCase casoDeUso, CancellationToken cancellationToken) =>
    {
      var validacion = await validator.ValidateAsync(dto, cancellationToken);
      if (!validacion.IsValid) return Results.ValidationProblem(validacion.ToDictionary());
      var resultado = await casoDeUso.EjecutarAsync(autorId, dto, cancellationToken);
      return resultado is null ? Results.NotFound() : Results.Created((string?)null, resultado);
    }).WithName("AgregarLibrosAutor");

    return grupo;
  }
}
