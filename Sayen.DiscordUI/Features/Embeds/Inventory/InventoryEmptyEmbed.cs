using Discord;

namespace Sayen.DiscordUI.Features.Embeds.Notifications;

internal class InventoryEmptyEmbed: CustomEmbed
{
    private readonly Inventory _inventory;
    private readonly IUser _user;

    public InventoryEmptyEmbed(Inventory inventory, IUser user)
    {
        _inventory = inventory;
        _user = user;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder()
            .WithTitle($":package: Инвентарь  {_user.Username}  `{_inventory.NumberOfItems} / {_inventory.Capacity}`")
            .WithColor(Color.Blue)
            .WithDescription($"```Инвентарь пуст```");
        
        return embedBuilder.Build();
    }
}