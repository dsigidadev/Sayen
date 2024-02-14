using Discord;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Notifications;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Events;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;
using Microsoft.Extensions.Options;
using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.App.Handlers;

public class LevelIncreaseHandler : INotificationHandler<LevelIncreaseEvent>
{
    private readonly ILogger _logger;
    private readonly DiscordSocketClient _bot;
    private readonly BotOptions _botOptions;

    public LevelIncreaseHandler(
        ILogger logger,
        DiscordSocketClient bot,
        IOptions<BotOptions> botOptions)
    {
        _logger = logger;
        _bot = bot;
        _botOptions = botOptions.Value;
    }

    public async Task HandleAsync(LevelIncreaseEvent @event)
    {
        _logger.Information($"The user {@event.UserId} recieved a level {@event.Level}");
        var channel = _bot.GetChannel(_botOptions.NoticeChannelId) as ISocketMessageChannel;
        var embed = EmbedCreator.Create(new LevelNotificationEmbed((uint)@event.Level));
        await channel
        .SendMessageAsync(
                $"{MentionUtils.MentionUser(@event.UserId)}", embed: embed);
    }
}
