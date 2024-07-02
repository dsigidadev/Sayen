using Discord.WebSocket;

namespace Sayen.DiscordUI.Notifications
{
    public sealed record MessageRecievedEvent(SocketMessage MessageContext) : IEvent;
}