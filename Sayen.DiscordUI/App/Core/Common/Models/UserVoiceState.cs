using Discord.WebSocket;

namespace Sayen.DiscordUI
{
    public sealed record UserVoiceState
        (SocketGuildUser User, SocketVoiceState OldState, SocketVoiceState NewState);
}