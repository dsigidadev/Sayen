using Discord;

namespace Sayen.DiscordUI.Domain.Common.Factory
{
    public class ButtonFactory
    {
        public static ButtonBuilder CreateLinkButton(string name, string url)
            => new ButtonBuilder()
                    .WithLabel($"🔗 {name}")
                    .WithStyle(ButtonStyle.Link)
                    .WithUrl(url);

        public static ButtonBuilder CreateButton(string name, string id, ButtonStyle style)
            => new ButtonBuilder()
                    .WithLabel(name)
                    .WithStyle(style)
                    .WithCustomId(id);
    }
}
