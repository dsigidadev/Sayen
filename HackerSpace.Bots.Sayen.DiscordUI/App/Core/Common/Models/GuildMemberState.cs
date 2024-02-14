using Discord.WebSocket;
using Discord;

namespace HackerSpace.Bots.Sayen.DiscordUI.App;

public record GuildMemberState(Cacheable<SocketGuildUser, ulong> oldUserState, SocketGuildUser newUserState);
