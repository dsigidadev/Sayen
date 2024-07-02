using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Notifications;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.App.Utils.Options;
using Sayen.DiscordUI.Domain.Events;
using Sayen.DiscordUI.Features.Embeds.Notifications;
using Serilog;

namespace Sayen.DiscordUI.Features.Handlers;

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
