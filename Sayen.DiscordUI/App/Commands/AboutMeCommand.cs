using Discord.Interactions;
using Sayen.DiscordUI.Embeds;
using Sayen.DiscordUI.SlashCommands;

namespace Sayen.DiscordUI.Commands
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