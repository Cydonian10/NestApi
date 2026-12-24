namespace MinimalNow.Common;

/// <summary>Representa el valor obtenido o un error esperado del caso de uso.</summary>
public abstract record Result<T>
{
    private Result() { }

    public sealed record Success(T Value) : Result<T>;
    public sealed record Failure(Error Error) : Result<T>;

    public static implicit operator Result<T>(T value) => new Success(value);
    public static implicit operator Result<T>(Error error) => new Failure(error);
}

public readonly record struct Unit;
