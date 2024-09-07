using Discord;

namespace Sayen.DiscordUI.Features.Embeds.Error;

internal class BadRequestEmbed : CustomEmbed
{
    private readonly string _description;

    public BadRequestEmbed(string description)
    {
        _description = description;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder();
        var embed = embedBuilder
            .WithTitle($"🚷 Bad Request 404 🚷")
            .WithDescription(_description)
            .WithColor(Color.Red);

        return embed.Build();
    }
}
