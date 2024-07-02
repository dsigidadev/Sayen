using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Common.Models
{
    public sealed record UserVoiceState
        (SocketGuildUser User, SocketVoiceState OldState, SocketVoiceState NewState);
}