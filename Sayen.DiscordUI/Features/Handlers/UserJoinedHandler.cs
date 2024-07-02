using Sayen.DiscordUI.App.Notifications;
using Sayen.DiscordUI.App.Notifications.Events;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Serilog;

namespace Sayen.DiscordUI.Features.Handlers;

public class UserJoinedHandler : INotificationHandler<UserJoinedEvent>
{
    private readonly IRoleManager _roleManager;
    private readonly ILogger _logger;

    public UserJoinedHandler(
        IRoleManager roleManager, ILogger logger)
    {
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task HandleAsync(UserJoinedEvent @event)
    {
        _logger.Information($"Пользователь {@event.User.GlobalName} зашел на сервер");

        var roles = await _roleManager.GetRolesAsync();
        if(!roles.Payload.Any())
        {
            _logger.Fatal($"Не удалось получить роли с сервера");
            return;
        }

        var minRole = roles.Payload.OrderBy(r => r.Level).FirstOrDefault();
        if(minRole is null)
        {
            _logger.Fatal($"Минимальная роль не найдена");
            return;
        }
        await _roleManager.ChangeUserRoleAsync(@event.User.Id, minRole.Id);
        _logger.Information($"Выдаем новому пользователю роль {minRole.Name}");
    }
}
