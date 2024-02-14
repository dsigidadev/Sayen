namespace HackerSpace.Bots.Sayen.DiscordUI.Entities;

public record DealResult
{
    public DealResult(bool status, string message, DealParameters parameters, DateTimeOffset created)
    {
        Status = status;
        Message = message;
        Parameters = parameters;
        Created = created;
    }

    public bool Status { get; init; }
    public string Message { get; init; }
    public DealParameters Parameters { get; init; }
    public DateTimeOffset Created { get; init; }
}
