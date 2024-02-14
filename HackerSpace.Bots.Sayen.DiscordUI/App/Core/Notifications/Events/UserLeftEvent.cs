using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public sealed record UserLeftEvent(SocketGuild Guild, SocketUser User) : IEvent;
}