using Microsoft.AspNetCore.SignalR.Client;

namespace Sayen.DiscordUI.Domain.Hubs;

public class MonitoringHub : IHubConnection<MonitoringHub>
{
    private readonly HubConnection _hubConnection;
    public MonitoringHub(HubConnection monitoringHubConnection)
    {
        _hubConnection = monitoringHubConnection;
    }
    public HubConnection Hub => _hubConnection;
}
