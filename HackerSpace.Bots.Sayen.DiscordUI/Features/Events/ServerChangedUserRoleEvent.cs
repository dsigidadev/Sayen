using HackerSpace.Bots.Sayen.DiscordUI.Notifications;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Events;

public record ServerChangedUserRoleEvent(ulong RoleId, ulong UserId) : IEvent;

