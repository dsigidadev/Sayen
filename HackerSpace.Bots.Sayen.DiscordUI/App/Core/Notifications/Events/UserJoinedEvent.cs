using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public sealed record UserJoinedEvent(SocketGuildUser User) : IEvent;
}