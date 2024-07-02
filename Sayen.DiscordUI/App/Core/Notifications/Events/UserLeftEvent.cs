using Discord.WebSocket;

namespace Sayen.DiscordUI.Notifications
{
    public sealed record UserLeftEvent(SocketGuild Guild, SocketUser User) : IEvent;
}