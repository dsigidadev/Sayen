using Discord.Interactions;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds;
using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;

namespace HackerSpace.Bots.Sayen.DiscordUI.Commands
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