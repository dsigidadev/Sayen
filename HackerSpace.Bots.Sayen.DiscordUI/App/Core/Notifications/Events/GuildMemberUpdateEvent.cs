using Discord;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;

namespace HackerSpace.Bots.Sayen.DiscordUI.App.Core.Notifications.Events;

public record GuildMemberUpdateEvent(Cacheable<SocketGuildUser, ulong> OldState, SocketGuildUser NewState) : IEvent;