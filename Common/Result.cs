namespace MinimalNow.Common;

public abstract record Result<T, TError>
{
    private Result() { }

    public sealed record Success(T Value) : Result<T, TError>;
    public sealed record Failure(TError Error) : Result<T, TError>;

}

public readonly record struct Unit;
