using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Notifications;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.App.Utils.Options;
using Sayen.DiscordUI.Domain.Events;
using Sayen.DiscordUI.Features.Embeds.Economy;
using Serilog;

namespace Sayen.DiscordUI.Features.Handlers;

public class TransactionCreatedHandler : INotificationHandler<TransactionEvent>
{
    private readonly ILogger _logger;
    private readonly DiscordSocketClient _bot;
    private readonly BotOptions _botOptions;

    public TransactionCreatedHandler(
        ILogger logger, 
        DiscordSocketClient bot, 
        IOptions<BotOptions> botOptions)
    {
        _logger = logger;
        _bot = bot;
        _botOptions = botOptions.Value;
    }

    public async Task HandleAsync(TransactionEvent @event)
    {
        _logger.Information($"New transaction notification {@event.Notification.WalletId}");
        var channel = _bot.GetChannel(_botOptions.NoticeChannelId) as ISocketMessageChannel;
        var sender = await channel.GetUserAsync(@event.Notification.From);
        var reciever = await channel.GetUserAsync(@event.Notification.WalletId);
        await channel.SendMessageAsync
            (embed: EmbedCreator.Create(new TransactionNoticeEmbed((IGuildUser)sender, (IGuildUser)reciever, @event.Notification)));
    }
}
