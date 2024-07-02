//using Discord.Interactions;
//using Sayen.DiscordUI.SlashCommands;

//namespace Sayen.DiscordUI.Commands
//{
//    public class RandomNumberCommand : Interaction
//    {
//        private Random _random = new();

//        [SlashCommand("random", "Randomizer from 0 to 9")]
//        public async Task Randomize()
//        {
//            await RespondAsync($"{GuildUser.DisplayName} выпала цифра {_random.Next(0, 9)}");
//        }
//    }
//}