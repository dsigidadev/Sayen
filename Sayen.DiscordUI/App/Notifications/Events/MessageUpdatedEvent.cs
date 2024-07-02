using Discord;
using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record MessageUpdatedEvent
        (Cacheable<IMessage, ulong> Before, SocketMessage After, ISocketMessageChannel Channel) : IEvent;
}