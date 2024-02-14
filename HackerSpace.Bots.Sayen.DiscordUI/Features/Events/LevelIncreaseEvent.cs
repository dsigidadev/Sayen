using HackerSpace.Bots.Sayen.DiscordUI.Notifications;
using System.Reflection.Emit;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Events;

public record class LevelIncreaseEvent(ulong UserId, int Level) : IEvent;
