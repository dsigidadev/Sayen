using Discord;
using Sayen.DiscordUI.App.Abstractions;

namespace Sayen.DiscordUI.App.Logging.Embeds
{
    public class InfoEmbed : LoggingEmbed, IEmbedCreator
    {
        public InfoEmbed
            (string errorMessage, Exception? exception, string? description) : base(errorMessage, exception, description)
        {
            IconUrl = "https://www.iconsdb.com/icons/preview/tropical-blue/info-xxl.png";
        }

        public Embed Create()
        {
            var embedBuilder = new EmbedBuilder();
            embedBuilder.WithAuthor($"INFO: {ErrorMessage}", IconUrl)
                .WithColor(Color.Blue);
            if (Description is not null) embedBuilder.WithDescription(Description);
            else embedBuilder.WithDescription("Дополнительная информация отсутствует...");

            return embedBuilder.Build();
        }
    }
}