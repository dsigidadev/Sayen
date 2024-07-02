using Microsoft.AspNetCore.SignalR.Client;

namespace Sayen.DiscordUI.Features;

public interface IHubConnection<THub>
{
    public HubConnection Hub { get; }
}
