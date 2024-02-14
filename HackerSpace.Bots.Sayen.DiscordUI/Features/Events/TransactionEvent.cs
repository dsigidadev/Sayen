using HackerSpace.Bots.Sayen.DiscordUI.Common.Models;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Events;

public record TransactionEvent(TransactionDetails Notification) : IEvent;

