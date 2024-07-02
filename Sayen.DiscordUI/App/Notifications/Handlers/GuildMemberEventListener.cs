using Discord;
using Discord.WebSocket;
using Sayen.DiscordUI.App.Notifications.Events;
using Serilog;

namespace Sayen.DiscordUI.App.Notifications.Handlers;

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
