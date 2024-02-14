using Discord;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.Bots.Sayen.DiscordUI.Logging.Embeds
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