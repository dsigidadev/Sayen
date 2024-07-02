using Serilog;

namespace Sayen.DiscordUI.App.Notifications.Handlers
{
    internal abstract class EventListener
    {
        public EventListener(IPublisher publisher, ILogger logger)
        {
            Publisher = publisher;
            Logger = logger;
        }

        protected ILogger Logger { get; private set; }
        protected IPublisher Publisher { get; private set; }
    }
}