using Sayen.DiscordUI.App.Notifications.Events;

namespace Sayen.DiscordUI.App.Notifications
{
    public interface INotificationHandler<in TEvent> where TEvent : IEvent
    {
        Task HandleAsync(TEvent @event);
    }
}