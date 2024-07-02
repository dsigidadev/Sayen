using Sayen.DiscordUI.Common.Models;
using Sayen.DiscordUI.Notifications;

namespace Sayen.DiscordUI.Features.Events;

public record TransactionEvent(TransactionDetails Notification) : IEvent;

