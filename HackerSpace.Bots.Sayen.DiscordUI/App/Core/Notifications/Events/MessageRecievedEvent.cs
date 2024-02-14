using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public sealed record MessageRecievedEvent(SocketMessage MessageContext) : IEvent;
}