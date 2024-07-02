using Discord;
using Sayen.DiscordUI.App.Abstractions;

namespace Sayen.DiscordUI.App.Logging.Embeds
{
    public class DebugEmbed : LoggingEmbed, IEmbedCreator
    {
        private readonly string _iconUrl = "https://www.iconsdb.com/icons/preview/guacamole-green/bug-xxl.png";
        public DebugEmbed(string errorMessage, Exception? exception, string? description) : base(errorMessage, exception, description)
        {
        }

        public Embed Create()
        {
            var embedBuilder = new EmbedBuilder();
            embedBuilder.WithAuthor($"DEBUG: {ErrorMessage}", _iconUrl)
                .WithColor(Color.Green);
            if (Description is not null) embedBuilder.WithDescription(Description);
            else embedBuilder.WithDescription("Дополнительная информация отсутствует...");

            return embedBuilder.Build();
        }
    }
}