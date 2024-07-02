using Microsoft.AspNetCore.SignalR.Client;

namespace Sayen.DiscordUI.Domain.Hubs;

public interface IHubConnection<THub>
{
    public HubConnection Hub { get; }
}
