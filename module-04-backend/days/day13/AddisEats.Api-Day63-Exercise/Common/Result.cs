namespace AddisEats.Api.Common;

// An expected failure is not an exception. The status travels with
// the error because the service knows a closed restaurant is 409.
public record Error(string Code, string Message, int Status);

public class Result<T>
{
    public T? Value { get; init; }
    public Error? Error { get; init; }
    public bool IsSuccess => Error is null;

    public static Result<T> Ok(T value) => new() { Value = value };
    public static Result<T> Fail(string code, string message, int status)
        => new() { Error = new Error(code, message, status) };
}
