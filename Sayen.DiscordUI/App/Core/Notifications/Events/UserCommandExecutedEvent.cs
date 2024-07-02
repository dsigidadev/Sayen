using Discord.WebSocket;

namespace Sayen.DiscordUI.Notifications
{
    public sealed record UserCommandExecutedEvent(SocketUserCommand User) : IEvent;
}