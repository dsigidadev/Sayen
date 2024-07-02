using Discord;
using Discord.WebSocket;
using Sayen.DiscordUI.App.Notifications.Events;
using Serilog;

namespace Sayen.DiscordUI.App.Notifications.Handlers
{
    internal class MessageEventListener : EventListener
    {
        public MessageEventListener
            (IPublisher publisher, ILogger logger) : base(publisher, logger) { }

        internal async Task MessageReceived(SocketMessage message)
        {
            _ = Task.Run(async () =>
            {
                await Publisher.PublishAsync(new MessageRecievedEvent(message));
            });
            await Task.CompletedTask;
        }

        internal async Task MessageCommandExecuted(SocketMessageCommand message)
        {
            _ = Task.Run(async () =>
            {
                await Publisher.PublishAsync(new MessageCommandExecutedEvent(message));
            });
            await Task.CompletedTask;
        }

        internal async Task MessageDeleted(Cacheable<IMessage, ulong> message, Cacheable<IMessageChannel, ulong> channel)
        {
            _ = Task.Run(async () =>
            {
                await Publisher.PublishAsync(new MessageDeletedEvent(message, channel));
            });
            await Task.CompletedTask;
        }

        internal async Task MessageUpdated(Cacheable<IMessage, ulong> before, SocketMessage after, ISocketMessageChannel channel)
        {
            _ = Task.Run(async () =>
            {
                await Publisher.PublishAsync(new MessageUpdatedEvent(before, after, channel));
            });
            await Task.CompletedTask;
        }
    }
}