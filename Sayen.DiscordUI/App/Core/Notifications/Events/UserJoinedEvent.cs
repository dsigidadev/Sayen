using Discord.WebSocket;

namespace Sayen.DiscordUI.Notifications
{
    public sealed record UserJoinedEvent(SocketGuildUser User) : IEvent;
}