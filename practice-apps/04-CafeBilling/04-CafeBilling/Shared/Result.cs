namespace Shared;

public sealed record ResultError(string Code, string Reason);

public sealed class Result<T>
{
    private Result(bool isSuccess, T? data, ResultError? error)
    {
        IsSuccess = isSuccess;

        Data = data;

        Error = error;
    }

    public bool IsSuccess
    {
        get;
    }

    [System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Error))]
    public bool IsFailure => !IsSuccess;

    public T? Data
    {
        get;
    }

    public ResultError? Error
    {
        get;
    }

    public static Result<T> Success(T data) => new(true, data, null);

    public static Result<T> Failure(string code, string reason) =>
        new(false, default, new ResultError(code, reason));
}
