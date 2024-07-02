using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record UserJoinedEvent(SocketGuildUser User) : IEvent;
}