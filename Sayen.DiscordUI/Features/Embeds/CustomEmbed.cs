using Discord;
using Sayen.DiscordUI.App.Abstractions;

namespace Sayen.DiscordUI.Features.Embeds
{
    internal abstract class CustomEmbed : IEmbedCreator
    {
        protected virtual Color EmbedColor => Color.Green;

        protected DateTimeOffset CurrentTime => DateTimeOffset.UtcNow.ToLocalTime();

        public EmbedFooterBuilder CreateFooter(string text = "", string iconUrl = "")
            => new EmbedFooterBuilder()
                    .WithText(text)
                    .WithIconUrl(iconUrl);

        public EmbedFieldBuilder CreateField(string title, string text, bool inline = false)
            => new EmbedFieldBuilder()
                .WithName(title)
                .WithValue(text)
                .WithIsInline(inline);

        public abstract Embed Create();
    }
}
