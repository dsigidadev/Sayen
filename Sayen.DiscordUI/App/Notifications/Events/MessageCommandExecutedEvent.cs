using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record MessageCommandExecutedEvent(SocketMessageCommand arg) : IEvent;
}