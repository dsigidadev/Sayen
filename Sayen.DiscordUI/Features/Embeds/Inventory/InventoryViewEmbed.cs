using Discord;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Common.Utils;

namespace Sayen.DiscordUI.Features.Embeds.Notifications;

internal class InventoryViewEmbed : CustomEmbed
{
    private readonly Inventory _inventory;
    private readonly IUser _user;

    public InventoryViewEmbed(Inventory inventory, IUser user)
    {
        _inventory = inventory;
        _user = user;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder()
            .WithTitle($":package: Инвентарь  {_user.Username}  `{_inventory.NumberOfItems} / {_inventory.Capacity}`")
            .WithColor(Color.Blue);

        foreach (var item in _inventory.Slots.Items)
        {
            var rarotyIcon = $"{ RareUtils.GetRarityIcon(item.Rarity) }";
            var canBeSlod = (item.Properties & ItemProperties.IsSellable) != 0 ? $"| Цена: {item.Price} " : string.Empty;
            embedBuilder.AddField($"{item.IconUrl}   {rarotyIcon}  {item.Title} `x{item.Count}`",
                $"```{item.Description}```\n", inline: true);
        }

        return embedBuilder.Build();
    }
}
