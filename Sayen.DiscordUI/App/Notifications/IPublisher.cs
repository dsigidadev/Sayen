using Sayen.DiscordUI.App.Notifications.Events;

namespace Sayen.DiscordUI.App.Notifications
{
    public interface IPublisher
    {
        Task PublishAsync<TEvent>(TEvent @event) where TEvent : IEvent;
    }
}