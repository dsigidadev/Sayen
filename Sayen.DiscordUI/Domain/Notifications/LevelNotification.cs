using Discord.WebSocket;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Utils.Options;
using Sayen.DiscordUI.Domain.Hubs;

namespace Sayen.DiscordUI.Domain.Notifications;

public class LevelNotification : INotifyInitializer
{
    private IHubConnection<NotificationHub> _connection;
    private readonly ILogger _logger;
    private readonly DiscordSocketClient _bot;
    private readonly BotOptions _botOptions;

    public LevelNotification(
        IHubConnection<NotificationHub> connection, 
        ILogger logger, 
        DiscordSocketClient bot, 
        IOptions<BotOptions> botOptions)
    {
        _connection = connection;
        _logger = logger;
        _bot = bot;
        _botOptions = botOptions.Value;
    }

    public void Init()
    {
        _connection.Hub.On<ulong, uint>("NotifyAboutLevel", NotificationHandler);
    }

    private async Task NotificationHandler(ulong userId, uint level)
    {
        //_logger.LogInformation($"Пользователь {userId} получил новый уровень {level}-й");
        //var channel = _bot.GetChannel(_botOptions.NoticeChannelId) as ISocketMessageChannel;
        //var embed = EmbedCreator.Create(new LevelNotificationEmbed(level));
        //await channel
        //.SendMessageAsync(
        //        $"{MentionUtils.MentionUser(userId)}", embed: embed);
    }
}
