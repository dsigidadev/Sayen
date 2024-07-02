using Sayen.DiscordUI.App.Notifications.Events;
using Sayen.DiscordUI.Domain.Common.Models;

namespace Sayen.DiscordUI.Domain.Events;

public record TransactionEvent(TransactionDetails Notification) : IEvent;

