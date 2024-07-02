using Discord.WebSocket;

namespace Sayen.DiscordUI.Notifications
{
    public sealed record MessageCommandExecutedEvent(SocketMessageCommand arg) : IEvent;
}