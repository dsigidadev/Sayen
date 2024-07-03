using Discord.WebSocket;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Utils.Options;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Common.Settings;
using Sayen.DiscordUI.Domain.Interfaces;
using Sayen.DiscordUI.Domain.Interfaces.Api;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Serilog;

namespace Sayen.DiscordUI.Domain.Services;

public class RoleManager : IRoleManager
{
    private readonly IHttpRequestService _httpRequestService;
    private readonly DiscordSocketClient _bot;
    private readonly ApiOptions _apiOptions;
    private readonly BotOptions _botSettings;
    private readonly ILogger _logger;
    private readonly IMemoryCache _memoryCache;
    private readonly IServerManagerApi _serverManagerApi;

    public RoleManager(
        IHttpRequestService httpRequestService,
        IOptions<ApiOptions> apiOptions,
        DiscordSocketClient bot,
        IOptions<BotOptions> botSettings,
        ILogger logger,
        IMemoryCache memoryCache,
        IServerManagerApi serverManagerApi)
    {
        
        _memoryCache = memoryCache;
        _httpRequestService = httpRequestService;
        _apiOptions = apiOptions.Value;
        _bot = bot;
        _botSettings = botSettings.Value;
        _logger = logger;
        _serverManagerApi = serverManagerApi;
    }


    public async Task<IResult<bool>> ChangeUserRoleAsync(ulong userId, ulong roleId)
    {
        var guild = _bot.GetGuild(_botSettings.GuildId);
        var user = guild.GetUser(userId);
        var newRole = guild.GetRole(roleId);

        await user.AddRoleAsync(newRole);
        return Result<bool>.Success(true);
    }

    public async Task<IResult<bool>> RemoveUserRoleAsync(ulong userId, ulong roleId)
    {
        var guild = _bot.GetGuild(_botSettings.GuildId);
        var user = guild.GetUser(userId);
        var role = guild.GetRole(roleId);
        if (role is null)
            return Result<bool>.Fail(ErrorCodes.None, "Роль не найдена");

        await user.RemoveRoleAsync(role);
        return Result<bool>.Success(true);
    }

    public async Task<ICollectionResult<ServerRole>> GetRolesAsync()
    {
        var roleExsistInTheCache =
            _memoryCache
            .TryGetValue(nameof(ServerRole), out IEnumerable<ServerRole> serverRoles);
        
        if (!roleExsistInTheCache)
        {
            var roles = await _serverManagerApi.GetServerRolesAsync();
            if (!roles.Any())
            {
                _logger.Error("Ошибка при получении ролей с сервера");
                return CollectionResult<ServerRole>.Fail(
                    ErrorCodes.InternalServerError, "Ошибка при получении ролей с сервера");
            }
            _memoryCache.Set(nameof(ServerRole), roles);
            return CollectionResult<ServerRole>.Success(roles);
        }
        return CollectionResult<ServerRole>.Success(serverRoles);
    }
}
