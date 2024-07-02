using Sayen.DiscordUI.App.Notifications.Events;

namespace Sayen.DiscordUI.Domain.Events;

public record class LevelIncreaseEvent(ulong UserId, int Level) : IEvent;
