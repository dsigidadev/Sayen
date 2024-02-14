using Discord;
using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public sealed record MessageDeletedEvent(Cacheable<IMessage, ulong> Message, Cacheable<IMessageChannel, ulong> Channel) : IEvent;
}