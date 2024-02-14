using HackerSpace.Bots.Sayen.DiscordUI.Features;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace HackerSpace.Bots.Sayen.DiscordUI.Definitions;

internal static class MonitoringDefinition
{
    internal static IDiscordSharpz UseMonitoring(this IDiscordSharpz bot)
    {
        var monitoringHub = bot.ServiceProvider.GetRequiredService<IHubConnection<MonitoringHub>>();
        var userService = bot.ServiceProvider.GetRequiredService<IUserService>();

        monitoringHub.Hub.StartAsync();

        monitoringHub.Hub.On<ulong>("ErrorResponse", userService.RegisterNewUserAsync);

        return bot;
    }
}
