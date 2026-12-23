using Npgsql;

namespace MinimalNow.Database;

internal static class ErroresPostgres
{
  public static bool EsReferenciaAutor(this Exception error) =>
    error.GetBaseException() is PostgresException
    {
      SqlState: PostgresErrorCodes.ForeignKeyViolation,
      ConstraintName: "FK_LibrosAutores_Autores_AutorId"
    };
}
