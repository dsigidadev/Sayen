using Microsoft.AspNetCore.SignalR.Client;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features;

public class MonitoringHub : IHubConnection<MonitoringHub>
{
    private readonly HubConnection _hubConnection;
    public MonitoringHub(HubConnection monitoringHubConnection)
    {
        _hubConnection = monitoringHubConnection;
    }
    public HubConnection Hub => _hubConnection;
}
