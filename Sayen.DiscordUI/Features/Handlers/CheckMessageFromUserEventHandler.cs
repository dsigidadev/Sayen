using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Sayen.DiscordUI.App.Notifications;
using Sayen.DiscordUI.App.Notifications.Events;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Hubs;

namespace Sayen.DiscordUI.Features.Handlers;

public class CheckMessageFromUserEventHandler : INotificationHandler<MessageRecievedEvent>
{
    private readonly IHubConnection<MonitoringHub> _connection;
    private readonly ILogger<CheckMessageFromUserEventHandler> _logger;
    private readonly IMemoryCache _memoryCache;

    public CheckMessageFromUserEventHandler
        (IHubConnection<MonitoringHub> connection,
        ILogger<CheckMessageFromUserEventHandler> logger,
        IMemoryCache memoryCache)
    {
        _connection = connection;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task HandleAsync(MessageRecievedEvent @event)
    {
        if (@event.MessageContext.Author.IsBot)
            return;
        var globalName = @event.MessageContext.Author.GlobalName;
        _logger.LogInformation($"Message received from {globalName}, time {DateTime.UtcNow.ToLocalTime()}");
        var userId = @event.MessageContext.Author.Id;
        var inCache = _memoryCache.TryGetValue(userId, out DateTimeOffset date);
        if (!inCache)
            _memoryCache.Set(userId, DateTimeOffset.UtcNow);

        if (date.AddSeconds(30) < DateTimeOffset.UtcNow)
        {
            var random = (uint)new Random().Next(5, 15);
            _logger.LogInformation($"Updating user {globalName} experience, giving out {random} units of experience");
            await _connection
                .Hub
                .InvokeAsync("SendStatisticsAsync", new UpdatedStatistics(@event.MessageContext.Author.Id, random));
            _memoryCache.Set(userId, DateTimeOffset.UtcNow);
        }
    }
}
