using Discord;
using Sayen.DiscordUI.App.Abstractions;

namespace Sayen.DiscordUI.App.Logging.Embeds
{
    public class WarningEmbed : LoggingEmbed, IEmbedCreator
    {
        public WarningEmbed
            (string errorMessage, Exception? exception, string? description) : base(errorMessage, exception, description)
        {
            IconUrl = "https://www.iconsdb.com/icons/preview/orange/warning-7-xxl.png";
        }

        public Embed Create()
        {
            var embedBuilder = new EmbedBuilder();
            embedBuilder.WithAuthor($"WARNING: {ErrorMessage}", IconUrl)
                .WithColor(Color.Orange);
            if (Description is not null) embedBuilder.WithDescription(Description);
            else embedBuilder.WithDescription("Дополнительная информация отсутствует...");

            return embedBuilder.Build();
        }
    }
}