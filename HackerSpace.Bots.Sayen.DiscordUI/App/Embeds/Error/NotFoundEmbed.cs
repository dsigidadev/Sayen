using Discord;

namespace HackerSpace.Bots.Sayen.DiscordUI.Embeds.Error;

internal class NotFoundEmbed : CustomEmbed
{
    private readonly string _description;

    public NotFoundEmbed(string description)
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
