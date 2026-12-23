namespace MinimalNow.Common;

/// <summary>Traduce el resultado del caso de uso al contrato HTTP.</summary>
public static class ResultExtensions
{
  public static IResult ToHttpResult<T>(this Result<T, Error> resultado, Func<T, IResult> exito) =>
    resultado switch
    {
      Result<T, Error>.Success(var valor) => exito(valor),
      Result<T, Error>.Failure(var error) => error.ToProblemDetails(),
      _ => throw new InvalidOperationException("Resultado desconocido.")
    };

  public static IResult ToProblemDetails(this Error error)
  {
    var extensiones = new Dictionary<string, object?> { ["code"] = error.Codigo };
    if (error.Tipo == TipoError.Validacion)
      return Results.ValidationProblem(error.Campos ?? new Dictionary<string, string[]>(),
        title: "Datos inválidos", detail: error.Mensaje, extensions: extensiones);

    var (estado, titulo) = error.Tipo switch
    {
      TipoError.NoEncontrado => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
      TipoError.Conflicto => (StatusCodes.Status409Conflict, "Conflicto con el estado del recurso"),
      _ => throw new ArgumentOutOfRangeException(nameof(error))
    };
    return Results.Problem(statusCode: estado, title: titulo, detail: error.Mensaje, extensions: extensiones);
  }
}
