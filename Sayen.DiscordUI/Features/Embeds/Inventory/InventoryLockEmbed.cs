using Discord;
using Sayen.DiscordUI.Domain.Common.Enums;

namespace Sayen.DiscordUI.Features.Embeds;

internal class InventoryLockEmbed: CustomEmbed
{
    private readonly Lock _state;
    private readonly IUser _user;

    public InventoryLockEmbed(Lock state, IUser user)
    {
        _state = state;
        _user = user;
    }

    public override Embed Create()
    {

        var embedBuilder = new EmbedBuilder()
            .WithTitle($":package: Инвентарь  {_user.Username} был успешно {GetStringState(_state)}")
            .WithColor(GetColorState(_state));
        
        return embedBuilder.Build();
    }
    
    private Color GetColorState(Lock state)
        => state switch
        {
            Lock.Open => Color.Green,
            _ => Color.Red
        };
    
    private string GetStringState(Lock state)
        => state switch
        {
            Lock.Open => "открыт",
            _ => "скрыт"
        };
}