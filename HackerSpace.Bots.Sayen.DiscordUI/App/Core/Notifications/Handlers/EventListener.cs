using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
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