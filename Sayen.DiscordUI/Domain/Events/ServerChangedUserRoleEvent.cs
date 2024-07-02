using Sayen.DiscordUI.App.Notifications.Events;

namespace Sayen.DiscordUI.Domain.Events;

public record ServerChangedUserRoleEvent(ulong RoleId, ulong UserId) : IEvent;

