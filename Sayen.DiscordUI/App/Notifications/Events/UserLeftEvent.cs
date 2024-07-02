using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public sealed record UserLeftEvent(SocketGuild Guild, SocketUser User) : IEvent;
}