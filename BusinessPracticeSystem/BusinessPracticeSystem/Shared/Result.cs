#nullable enable
namespace BusinessPracticeSystem.Shared;

#region Related declarations

public sealed class Result<T>
{
    public bool IsSuccess
    {
        get;
        private init;
    }

    public bool IsError => !IsSuccess;

    public bool IsValidationError => Type == EnumRespType.ValidationError;

    public bool IsSystemError => Type == EnumRespType.SystemError;

    public bool IsDataError => Type == EnumRespType.Error;

    public bool IsNotFound => Type == EnumRespType.NotFound;

    public bool IsDuplicateRecord => Type == EnumRespType.DuplicateRecord;

    public bool IsInvalidData => Type == EnumRespType.InvalidData;

    public bool IsBadRequest => Type == EnumRespType.BadRequest;

    public EnumRespType Type
    {
        get;
        init;
    }

    public T Data
    {
        get;
        private init;
    } = default!;

    public string Message
    {
        get;
        private init;
    } = string.Empty;

    private static Result<T> Create(EnumRespType type, string message, T data = default!) => new()
    {
        IsSuccess = type == EnumRespType.Success,
        Type = type,
        Data = data,
        Message = message
    };

    public static Result<T> FromError<TOther>(Result<TOther> other) => Create(
        (EnumRespType)(int)other.Type,
        other.Message);

    public static Result<T> Success(T data, string message = "Success") => Create(EnumRespType.Success, message, data);

    public static Result<T> ValidationError(string message, T data = default!) => Create(
        EnumRespType.ValidationError,
        message,
        data);

    public static Result<T> SystemError(string message, T data = default!) => Create(
        EnumRespType.SystemError,
        message,
        data);

    public static Result<T> Error(string message = "Some error occurred", T data = default!) => Create(
        EnumRespType.Error,
        message,
        data);

    public static Result<T> NotFoundError(string message = "Record not found", T data = default!) => Create(
        EnumRespType.NotFound,
        message,
        data);

    public static Result<T> DuplicateRecordError(string message = "Duplicate record", T data = default!) => Create(
        EnumRespType.DuplicateRecord,
        message,
        data);

    public static Result<T> InvalidDataError(string message = "Invalid data", T data = default!) => Create(
        EnumRespType.InvalidData,
        message,
        data);

    public static Result<T> BadRequestError(string message = "User input error", T data = default!) => Create(
        EnumRespType.BadRequest,
        message,
        data);

    public enum EnumRespType
    {
        None = 0,
        Success = 1,
        Error = 2,
        ValidationError = 3,
        SystemError = 4,
        NotFound = 5,
        DuplicateRecord = 6,
        InvalidData = 7,
        BadRequest = 8
    }
}

#endregion
