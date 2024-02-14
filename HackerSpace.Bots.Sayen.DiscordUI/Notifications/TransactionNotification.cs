using Discord;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI.Common.Models;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Economy;
using HackerSpace.Bots.Sayen.DiscordUI.Features;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications;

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
