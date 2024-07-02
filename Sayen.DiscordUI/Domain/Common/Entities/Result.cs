using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Interfaces;

namespace Sayen.DiscordUI.Domain.Common.Entities;

public class Result<T> : IResult<T>
{
    public Result(T payload)
    {
        Payload = payload;
        ErrorCode = ErrorCodes.None;
        ErrorMessage = string.Empty;
    }

    public Result(ErrorCodes errorCode, string errorMessage)
    {
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        Payload = default;
    }

    public T? Payload { get; init; }
    public string? ErrorMessage { get; init; }
    public ErrorCodes ErrorCode { get; init; }
    public bool IsSuccess => string.IsNullOrWhiteSpace(ErrorMessage);

    public static IResult<T> Success(T payload)
        => new Result<T>(payload);

    public static IResult<T> Fail(ErrorCodes errorCode, string errorMessage)
        => new Result<T>(errorCode, errorMessage);
}

public class CollectionResult<T> : Result<IEnumerable<T>>, ICollectionResult<T>
{
    public CollectionResult(IEnumerable<T> payload)
        : base(payload) { }

    public CollectionResult(ErrorCodes errorCode, string errorMessage)
        : base(errorCode, errorMessage) { }

    public int? Count
    {
        get
        {
            var isCollection = Payload is ICollection<T>;
            if (isCollection)
                return (Payload as ICollection<T>).Count;
            return 1;
        }
    }

    public static ICollectionResult<T> Success(IEnumerable<T> payload)
        => new CollectionResult<T>(payload);

    public static ICollectionResult<T> Fail(ErrorCodes errorCode, string errorMessage)
        => new CollectionResult<T>(errorCode, errorMessage);
}

