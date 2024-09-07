namespace Sayen.DiscordUI.Domain.Interfaces;

public interface IResponse<T>
{
    bool IsSuccess { get; }
    T? Value { get; }
    string? Error { get; }
}