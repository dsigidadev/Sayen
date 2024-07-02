using Sayen.DiscordUI.Common.Enums;

namespace Sayen.DiscordUI.Features;

public interface IResult<T>
{
    T? Payload { get; init; }
    string? ErrorMessage { get; init; }
    ErrorCodes ErrorCode { get; init; }
    bool IsSuccess { get; }
}

public interface ICollectionResult<T> : IResult<IEnumerable<T>>
{
    int? Count { get; }
}
