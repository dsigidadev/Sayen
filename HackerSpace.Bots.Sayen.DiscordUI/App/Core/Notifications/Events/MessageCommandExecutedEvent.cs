using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public sealed record MessageCommandExecutedEvent(SocketMessageCommand arg) : IEvent;
}