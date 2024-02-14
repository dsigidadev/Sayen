namespace HackerSpace.Bots.Sayen.DiscordUI.Logging.Embeds
{
    public abstract class LoggingEmbed
    {
        protected LoggingEmbed(string errorMessage, Exception? exception, string? description)
        {
            ErrorMessage = errorMessage;
            Exception = exception;
            Description = description;
        }

        protected string IconUrl { get; set; }
        protected string ErrorMessage { get; set; }
        protected Exception? Exception { get; set; }
        protected string? Description { get; set; }
    }
}