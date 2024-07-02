using Discord;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record MessageDeletedEvent(Cacheable<IMessage, ulong> Message, Cacheable<IMessageChannel, ulong> Channel) : IEvent;
}