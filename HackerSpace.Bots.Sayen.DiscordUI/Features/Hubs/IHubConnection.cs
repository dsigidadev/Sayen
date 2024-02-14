using Microsoft.AspNetCore.SignalR.Client;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features;

public interface IHubConnection<THub>
{
    public HubConnection Hub { get; }
}
