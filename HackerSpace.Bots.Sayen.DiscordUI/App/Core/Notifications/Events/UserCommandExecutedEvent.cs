using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public sealed record UserCommandExecutedEvent(SocketUserCommand User) : IEvent;
}