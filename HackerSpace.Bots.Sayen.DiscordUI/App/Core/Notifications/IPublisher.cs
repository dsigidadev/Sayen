namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public interface IPublisher
    {
        Task PublishAsync<TEvent>(TEvent @event) where TEvent : IEvent;
    }
}