using Discord;
using Sayen.DiscordUI.Domain.Common.Utils;

namespace Sayen.DiscordUI.Features.Embeds.Notifications;

internal class LevelNotificationEmbed : CustomEmbed
{
    private readonly uint _level;

    public LevelNotificationEmbed(uint level)
    {
        _level = level;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder();
        var embed = embedBuilder
            .WithThumbnailUrl("https://i.ibb.co/23kvqSx/84vaffws-3.png")
        .WithTitle($"Подключение прошло успешно")
            .WithDescription($"Твой уровень взлома повышен до `{_level}-го` уровня")
            .WithColor(GuildUtils.PurpleColor)
            .Build();
        return embed;
    }
}
