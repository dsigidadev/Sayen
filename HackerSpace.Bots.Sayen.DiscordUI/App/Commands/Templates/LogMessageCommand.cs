//using Discord.Interactions;
//using HackerSpace.Bots.Sayen.DiscordUI.Logger;
//using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;

//namespace DiscrodSharpz1.Commands
//{
//    public class LogMessageCommand : Interaction
//    {
//        private readonly IDiscordLogger _discordLogger;

//        public LogMessageCommand(IDiscordLogger discordLogger)
//            => _discordLogger = discordLogger;

//        [SlashCommand("log", "Log message")]
//        public async Task Randomize(string message)
//        {

//            await _discordLogger.LogWarningAsync("Все по пизде Денчик, фикси", $"Тут какая то ошибка, не ебу какая то но она произошла в {DateTime.Now}");

//            await RespondAsync(text: "Лог успешно создан");
//        }
//    }
//}