using HackerSpace.Bots.Sayen.DiscordUI.Features.Events;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;
using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.App.Handlers;

public class ServerChangedUserRoleHandler : INotificationHandler<ServerChangedUserRoleEvent>
{
    private readonly IRoleManager _roleManager;
    private readonly ILogger _logger;


    public ServerChangedUserRoleHandler(IRoleManager roleManager, ILogger logger)
    {
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task HandleAsync(ServerChangedUserRoleEvent @event)
    {
        _logger
            .Information($"Сервер изменил роль пользователя {@event.UserId}. Новая роль {@event.RoleId}");
        
        var roles = await _roleManager.GetRolesAsync();
        if (roles.Payload is null || !roles.Payload.Any())
        {
            _logger.Fatal($"Не удалось получить роли с сервера, изменение роли Discord недоступно");
            return;
        }

        foreach (var role in roles.Payload)
        {
            await _roleManager.RemoveUserRoleAsync(@event.UserId, role.Id);
        }
        await _roleManager.ChangeUserRoleAsync(@event.UserId, @event.RoleId);       
    }
}
