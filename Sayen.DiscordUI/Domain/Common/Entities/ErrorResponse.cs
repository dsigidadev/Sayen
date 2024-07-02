namespace Sayen.DiscordUI.Domain.Common.Entities;

public record ErrorResponse
{
    public ErrorResponse(int statusCode, string errorReason)
    {
        StatusCode = statusCode;
        ErrorReason = errorReason;
    }

    public int StatusCode { get; init; }
    public string ErrorReason { get; init; }
}
