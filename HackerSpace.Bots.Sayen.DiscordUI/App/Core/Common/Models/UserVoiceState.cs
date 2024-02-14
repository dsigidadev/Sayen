using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI
{
    public sealed record UserVoiceState
        (SocketGuildUser User, SocketVoiceState OldState, SocketVoiceState NewState);
}