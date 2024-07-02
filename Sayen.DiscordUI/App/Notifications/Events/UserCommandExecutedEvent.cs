using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record UserCommandExecutedEvent(SocketUserCommand User) : IEvent;
}