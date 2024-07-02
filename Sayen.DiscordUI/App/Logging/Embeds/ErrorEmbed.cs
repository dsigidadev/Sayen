using Discord;
using Sayen.DiscordUI.App.Abstractions;

namespace Sayen.DiscordUI.App.Logging.Embeds
{
    public sealed class ErrorEmbed : LoggingEmbed, IEmbedCreator
    {
        public ErrorEmbed
            (string errorMessage, Exception? exception, string? description) : base(errorMessage, exception, description)
        {
            IconUrl = "https://icons.iconarchive.com/icons/paomedia/small-n-flat/256/sign-error-icon.png";
        }

        public Embed Create()
        {
            var embedBuilder = new EmbedBuilder();
            embedBuilder.WithAuthor($"ERROR: {ErrorMessage}", IconUrl)
                .WithColor(Color.Red);
            if (Description is not null) embedBuilder.WithDescription(Description);
            else if (Exception is not null) embedBuilder.WithDescription($"{Exception.Source}: {Exception.Message}");
            else embedBuilder.WithDescription("Дополнительная информация отсутствует...");

            return embedBuilder.Build();
        }
    }
}