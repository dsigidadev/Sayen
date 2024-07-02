using Microsoft.AspNetCore.SignalR.Client;

namespace Sayen.DiscordUI.Domain.Hubs;

public class NotificationHub : IHubConnection<NotificationHub>
{
    private readonly HubConnection _hubConnection;
    public NotificationHub(HubConnection monitoringHubConnection)
    {
        _hubConnection = monitoringHubConnection;
    }
    public HubConnection Hub => _hubConnection;
}
