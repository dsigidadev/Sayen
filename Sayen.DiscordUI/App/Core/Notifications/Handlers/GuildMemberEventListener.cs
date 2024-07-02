using Discord;
using Discord.WebSocket;
using Microsoft.AspNet.SignalR.Messaging;
using Sayen.DiscordUI.App.Core.Notifications.Events;
using Sayen.DiscordUI.Notifications;
using Serilog;

namespace Sayen.DiscordUI.App.Core.Notifications.Handlers;

internal class GuildMemberEventListener : EventListener
{
    public GuildMemberEventListener(
        IPublisher publisher,
        ILogger logger) : base(publisher, logger) { }

    public async Task GuildMemberUpdate(Cacheable<SocketGuildUser, ulong> arg1, SocketGuildUser arg2)
    {
        _ = Task.Run(async () =>
        {
            await Publisher.PublishAsync(new GuildMemberUpdateEvent(arg1,arg2));
        });
        await Task.CompletedTask;
    }
}
