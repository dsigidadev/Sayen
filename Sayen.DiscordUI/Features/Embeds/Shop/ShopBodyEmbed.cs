using Discord;

namespace Sayen.DiscordUI.Features.Embeds.Shop;

internal class ShopBodyEmbed : CustomEmbed
{
    public override Embed Create()
    {
        var embed = new EmbedBuilder()
            .WithTitle("Welcome to the Shop!")
            .WithDescription("Explore our exclusive items available for purchase.")
            .WithUrl("https://your-shop-link.com")
            .WithColor(new Color(52, 152, 219)) // RGB color (same as #3498DB)
            .WithThumbnailUrl("https://your-shop-link.com/shop-icon.png")
                .AddField("🔥 **Limited Edition Sword**", "Price: 500 Gold\nRarity: Legendary\n[Buy Now](https://your-shop-link.com/item/limited-sword)")
                .AddField("✨ **Magic Potion**", "Price: 100 Gold\nRarity: Rare\n[Buy Now](https://your-shop-link.com/item/magic-potion)")
                .AddField("⚔️ **Warrior's Shield**", "Price: 250 Gold\nRarity: Epic\n[Buy Now](https://your-shop-link.com/item/warrior-shield)")
            .WithFooter(footer => footer
                .WithText("Shop now and gear up for your next adventure!")
                .WithIconUrl("https://your-shop-link.com/footer-icon.png"))
            .WithTimestamp(DateTimeOffset.Now)
            .Build();
        return embed;
    }
}