using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record MessageRecievedEvent(SocketMessage MessageContext) : IEvent;
}