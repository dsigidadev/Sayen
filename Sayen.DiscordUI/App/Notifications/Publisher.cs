using Microsoft.Extensions.DependencyInjection;
using Sayen.DiscordUI.App.Notifications.Events;

namespace Sayen.DiscordUI.App.Notifications
{
    public class Publisher : IPublisher
    {
        private readonly Dictionary<Type, List<object>> _subscribersAsyncMap = new();

        private readonly IServiceProvider _serviceProvider;

        public Publisher(IServiceProvider provider)
        {
            _serviceProvider = provider;
        }

        public void Subscribe(object handler, Type type)
        {
            if (!_subscribersAsyncMap.ContainsKey(type))
            {
                _subscribersAsyncMap.Add(type, new List<object>());
                _subscribersAsyncMap[type].Add(handler);
                return;
            }
            _subscribersAsyncMap[type].Add(handler);
        }

        public void Unsubscribe<TEvent>(INotificationHandler<TEvent> handler) where TEvent : IEvent
        {
            _subscribersAsyncMap.Remove(typeof(TEvent));
        }

        public async Task PublishAsync<TEvent>(TEvent @event) where TEvent : IEvent
        {
            var listOfTask = new List<Task>();
            var type = typeof(IEnumerable<INotificationHandler<TEvent>>);
            var subscribers = _serviceProvider.GetRequiredService(type);
            foreach (var item in ((INotificationHandler<TEvent>[])subscribers))
            {
                var task = Task.Run(() => item.HandleAsync(@event));
                listOfTask.Add(task);
            }

            await Task.WhenAll(listOfTask);
        }
    }
}