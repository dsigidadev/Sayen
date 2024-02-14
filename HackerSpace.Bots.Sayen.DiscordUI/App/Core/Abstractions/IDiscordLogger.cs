namespace HackerSpace.Bots.Sayen.DiscordUI.Logger
{
    public interface IDiscordLogger
    {
        Task LogDebugAsync(string message, string description = null, Exception exception = null);
        Task LogErrorAsync(string message, string description = null, Exception exception = null);
        Task LogInfoAsync(string message, string description = null, Exception exception = null);
        Task LogWarningAsync(string message, string description = null, Exception exception = null);
    }
}