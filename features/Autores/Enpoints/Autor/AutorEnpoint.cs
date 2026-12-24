using FluentValidation;
using MinimalNow.Common;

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


    grupo.MapGet("/{autorId:int}", async (int autorId, IObtenerAutorPorIdUseCase caso, CancellationToken ct) =>
    {
      var resultado = await caso.EjecutarAsync(autorId, ct);
      return resultado.ToHttpResult(autor => Results.Ok(autor));
    })
    .WithName("ObtenerAutorPorId")
    .Produces<AutorDto>(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status404NotFound);


    grupo.MapPost("/", async (
      CrearAutorDto dto, IValidator<CrearAutorDto> validador,
      ICrearAutorUseCase caso, CancellationToken ct) =>
    {
      var validacion = await validador.ValidateAsync(dto, ct);
      if (!validacion.IsValid)
        return Error.Validacion(validacion).ToProblemDetails();

      var resultado = await caso.EjecutarAsync(dto, ct);
      return resultado.ToHttpResult(valor => Results.Created((string?)null, valor));
    })
    .WithName("CrearAutor")
    .Produces<AutorDto>(StatusCodes.Status201Created)
    .ProducesValidationProblem();


    grupo.MapPost("/con-libros", async (
      CrearAutorConLibrosDto dto, IValidator<CrearAutorConLibrosDto> validador,
      ICrearAutorConLibrosUseCase caso, CancellationToken ct) =>
    {
      var validacion = await validador.ValidateAsync(dto, ct);
      if (!validacion.IsValid)
        return Error.Validacion(validacion).ToProblemDetails();

      var resultado = await caso.EjecutarAsync(dto, ct);
      return resultado.ToHttpResult(valor => Results.Created((string?)null, valor));
    })
    .WithName("CrearAutorConLibros")
    .Produces<AutorConLibrosDto>(StatusCodes.Status201Created)
    .ProducesValidationProblem();


    grupo.MapPost("/{autorId:int}/libros", async (
      int autorId, AgregarLibrosAutorDto dto, IValidator<AgregarLibrosAutorDto> validador,
      IAgregarLibrosAutorUseCase caso, CancellationToken ct) =>
    {
      var validacion = await validador.ValidateAsync(dto, ct);
      if (!validacion.IsValid)
        return Error.Validacion(validacion).ToProblemDetails();

      var resultado = await caso.EjecutarAsync(autorId, dto, ct);
      return resultado.ToHttpResult(valor => Results.Created((string?)null, valor));
    })
    .WithName("AgregarLibrosAutor")
    .Produces<AutorConLibrosDto>(StatusCodes.Status201Created)
    .ProducesValidationProblem()
    .ProducesProblem(StatusCodes.Status404NotFound);


    grupo.MapDelete("/{autorId:int}", async (int autorId, IEliminarAutorUseCase caso, CancellationToken ct) =>
    {
      var resultado = await caso.EjecutarAsync(autorId, ct);
      return resultado.ToHttpResult(_ => Results.NoContent());
    })
    .WithName("EliminarAutor")
    .Produces(StatusCodes.Status204NoContent)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict);

    return grupo;
  }
}
