//using Discord;
//using Discord.Interactions;
//using Sayen.DiscordUI.SlashCommands;

//namespace Sayen.DiscordUI.Commands
//{
//    public class CreateButtonCommand : Interaction
//    {
//        [SlashCommand("button", "Add debug button")]
//        public async Task Randomize()
//        {
//            var buttonBuilde = new ButtonBuilder()
//                .WithLabel("Submit").WithCustomId("submit").WithStyle(ButtonStyle.Primary);
//            var componentBuilder = new ComponentBuilder();
//            var components = componentBuilder
//            .WithButton(buttonBuilde).Build();

//            await RespondAsync(components: components);
//        }
//    }
//}