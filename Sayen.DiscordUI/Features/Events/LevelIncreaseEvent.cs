using System.Reflection.Emit;
using Sayen.DiscordUI.Notifications;

namespace Sayen.DiscordUI.Features.Events;

public record class LevelIncreaseEvent(ulong UserId, int Level) : IEvent;
