using Discord.Interactions;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Features.Embeds;

namespace Sayen.DiscordUI.Features.Commands
{
    public class AboutMeCommand : Interaction
    {
        public readonly InteractionService _interactionService;

        public AboutMeCommand(InteractionService interactionService)
            => _interactionService = interactionService;

        [SlashCommand("about", "Вывести возможности бота 🤖")]
        public async Task About()
            => await RespondAsync(
                embed: EmbedCreator.Create(
                    new AboutMeEmbed(_interactionService.SlashCommands)));
    }
}