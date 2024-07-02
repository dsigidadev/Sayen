using Sayen.DiscordUI.Notifications;

namespace Sayen.DiscordUI.Features.Events;

public record ServerChangedUserRoleEvent(ulong RoleId, ulong UserId) : IEvent;

