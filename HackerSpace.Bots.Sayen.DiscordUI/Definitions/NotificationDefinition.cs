using HackerSpace.Bots.Sayen.DiscordUI.Common.Models;
using HackerSpace.Bots.Sayen.DiscordUI.Features;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Events;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace HackerSpace.Bots.Sayen.DiscordUI.Definitions;

public static class NotificationDefinition
{
    public static void UseNotifications(this IDiscordSharpz discordSharpz)
    {
        var notifyConnection = discordSharpz.ServiceProvider.GetRequiredService<IHubConnection<NotificationHub>>();
        var publisher = discordSharpz.ServiceProvider.GetRequiredService<IPublisher>();

        notifyConnection.Hub.StartAsync();

        notifyConnection.Hub.On<TransactionDetails>("NotifyAboutTrnsaction",async noty =>
        {
            await publisher.PublishAsync(new TransactionEvent(noty));
        });

        notifyConnection.Hub.On<ulong, int>("NotifyAboutLevel",
            async (id, level) => await publisher.PublishAsync(new LevelIncreaseEvent(id, level)));

        notifyConnection.Hub.On<ulong, ulong>("NotifyAboutRole", async (roleId, userId) =>
            await publisher.PublishAsync(new ServerChangedUserRoleEvent(roleId, userId)));
    }

    //public async Task NotifyOfTransaction(TransactionNotification transaction)
    //{
    //    _logger.LogInformation($"New transaction notification {transaction.WalletId}");
    //    var channel = bot.Client.GetChannel(_notificationOptions.CurrentValue.DefaultChannelId) as ISocketMessageChannel;
    //    var sender = await channel.GetUserAsync(transaction.From);
    //    var reciever = await channel.GetUserAsync(transaction.WalletId);
    //    await channel.SendMessageAsync
    //        (embed: _walletEmbedCreator.CreateTransactionNoticeEmbed((IGuildUser)sender, (IGuildUser)reciever, transaction));
    //}

    //public async Task NotifyOfLevelIncrease(LevelNotification levelNotification)
    //{
    //    _logger.LogInformation($"The user {levelNotification.UserId} recieved a level {levelNotification.Level}");
    //    var channel = _bot.GetChannel(_notificationOptions.CurrentValue.DefaultChannelId) as ISocketMessageChannel;
    //    var embed = _statisticsEmbedCreator.CreateLevelNotificationEmbed(levelNotification);
    //    await channel
    //    .SendMessageAsync(
    //            $"{MentionUtils.MentionUser(levelNotification.UserId)}", embed: embed);
    //}

}
