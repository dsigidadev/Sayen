namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public interface INotificationHandler<in TEvent> where TEvent : IEvent
    {
        Task HandleAsync(TEvent @event);
    }
}