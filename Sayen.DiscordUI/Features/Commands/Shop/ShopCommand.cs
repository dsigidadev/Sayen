using Discord.Interactions;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Features.Embeds;
using Sayen.DiscordUI.Features.Embeds.Shop;

namespace Sayen.DiscordUI.Features.Commands.Shop;

public class ShopCommand: Interaction
{
    public readonly InteractionService _interactionService;

    public ShopCommand(InteractionService interactionService)
        => _interactionService = interactionService;

    [SlashCommand("shop", "Магазин")]
    public async Task About()
        => await RespondAsync(
            embed: EmbedCreator.Create(
                new ShopBodyEmbed()));
}