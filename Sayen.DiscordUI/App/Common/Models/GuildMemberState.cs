using Discord;
using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Common.Models;

public record GuildMemberState(Cacheable<SocketGuildUser, ulong> oldUserState, SocketGuildUser newUserState);
