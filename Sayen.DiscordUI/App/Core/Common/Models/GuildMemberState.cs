using Discord.WebSocket;
using Discord;

namespace Sayen.DiscordUI.App;

public record GuildMemberState(Cacheable<SocketGuildUser, ulong> oldUserState, SocketGuildUser newUserState);
