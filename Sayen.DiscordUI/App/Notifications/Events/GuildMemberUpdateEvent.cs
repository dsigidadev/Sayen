using Discord;
using Discord.WebSocket;

namespace Sayen.DiscordUI.App.Notifications.Events;

public record GuildMemberUpdateEvent(Cacheable<SocketGuildUser, ulong> OldState, SocketGuildUser NewState) : IEvent;