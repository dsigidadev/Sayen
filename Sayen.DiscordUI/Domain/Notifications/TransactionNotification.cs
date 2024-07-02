using Discord;
using Discord.WebSocket;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.App.Utils.Options;
using Sayen.DiscordUI.Domain.Common.Models;
using Sayen.DiscordUI.Domain.Hubs;
using Sayen.DiscordUI.Features.Embeds.Economy;
using Serilog;

namespace Sayen.DiscordUI.Domain.Notifications;

public class TransactionNotification : INotifyInitializer
{
    private IHubConnection<NotificationHub> _connection;
    private readonly ILogger _logger;
    private readonly DiscordSocketClient _bot;
    private readonly BotOptions _botOptions;

    public TransactionNotification(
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
        _connection.Hub.On<TransactionDetails>("NotifyAboutTrnsaction", Handle);       
    }

    private async Task Handle(TransactionDetails transaction)
    {
        _logger.Information($"Транзакция на кошелек {transaction.WalletId} " +
            $"прошла успешно, время {transaction.TimeOfEvent.ToLocalTime()}");
        var channel = _bot.GetChannel(_botOptions.NoticeChannelId) as ISocketMessageChannel;
        var sender = await channel.GetUserAsync(transaction.From);
        var reciever = await channel.GetUserAsync(transaction.WalletId);
        await channel.SendMessageAsync
            (embed: EmbedCreator.Create(
                new TransactionNoticeEmbed((IGuildUser)sender, 
                    (IGuildUser)reciever, transaction)));
    }
}
