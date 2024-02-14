using Microsoft.AspNetCore.SignalR.Client;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features;

public class NotificationHub : IHubConnection<NotificationHub>
{
    private readonly HubConnection _hubConnection;
    public NotificationHub(HubConnection monitoringHubConnection)
    {
        _hubConnection = monitoringHubConnection;
    }
    public HubConnection Hub => _hubConnection;
}
