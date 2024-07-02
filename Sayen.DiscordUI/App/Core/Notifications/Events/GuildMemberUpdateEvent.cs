using Discord;
using Discord.WebSocket;
using Sayen.DiscordUI.Notifications;

namespace Sayen.DiscordUI.App.Core.Notifications.Events;

public record GuildMemberUpdateEvent(Cacheable<SocketGuildUser, ulong> OldState, SocketGuildUser NewState) : IEvent;