namespace Encurtador.Application.Common;

public class Result<T>
{
    private Result(T value) => Value = value;
    private Result(Error error) => Error = error;

    public T? Value { get; }
    public Error? Error { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => Error is null;

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(Error error) => new(error);
}
