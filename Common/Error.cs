using FluentValidation.Results;

namespace MinimalNow.Common;

/// <summary>Fallo esperado de una operación.</summary>
public record Error(string Codigo, string Mensaje, TipoError Tipo, IDictionary<string, string[]>? Campos = null)
{
  public static Error Validacion(ValidationResult resultado) =>
    new("Solicitud.Invalida", "Revisa los campos indicados.", TipoError.Validacion, resultado.ToDictionary());
}

public enum TipoError { Validacion, NoEncontrado, Conflicto }
