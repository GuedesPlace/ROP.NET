namespace GuedesPlace.ROP;

public class Result<T>
{
    private Result(bool isSuccess, T? value, string? error = null, Exception? exception = null)
    {
        if (isSuccess && error != null)
        {
            throw new ArgumentException("Invalid error", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
        Exception = exception;
        Value = value;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public bool HasException => Exception != null;

    public string? Error { get; }

    public Exception? Exception { get; }

    public T? Value { get; }

    public static Result<T> Success(T? value)
    {
        return new Result<T>(true, value, null);
    }

    public static Result<T> Failure(string? error)
    {
        return new Result<T>(false, default, error, null);
    }

    public static Result<T> FailureWithException(string? error, Exception? exception)
    {
        return new Result<T>(false, default, error, exception);
    }
}
