using Discord;
using Discord.WebSocket;

namespace Sayen.DiscordUI.Notifications
{
    public sealed record MessageUpdatedEvent
        (Cacheable<IMessage, ulong> Before, SocketMessage After, ISocketMessageChannel Channel) : IEvent;
}