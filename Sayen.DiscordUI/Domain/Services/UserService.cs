using Discord.WebSocket;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Utils.Options;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Serilog;

namespace Sayen.DiscordUI.Domain.Services;

public class UserService : IUserService
{
    private readonly IHttpRequestService _httpRequestService;
    private readonly ILogger _logger;
    private readonly DiscordSocketClient _bot;
    private readonly BotOptions _botOptions;

    public UserService(
        IHttpRequestService httpRequestService,
        DiscordSocketClient bot,
        IOptions<BotOptions> botOptions,
        ILogger logger)
    {
        _httpRequestService = httpRequestService;
        _bot = bot;
        _botOptions = botOptions.Value;
        _logger = logger;
    }

    public async Task<bool> RegisterNewUserAsync(ulong userId)
    {
        var user = _bot.GetGuild(_botOptions.GuildId).GetUser(userId);
        UserRegisterRequest userRegister
                = new(user.Id,
                user.GlobalName,
                user.DisplayName,
                user.GetAvatarUrl(),
                625725858140913692);

        var response = await _httpRequestService.PostAsync<string, UserRegisterRequest>($"user", userRegister);
        if (response.ErrorResponse is not null)
        {
            _logger.Fatal($"Failed to register User {userRegister.GuildName} in the statistics system");
            return false;
        }
        _logger.Information($"User {userRegister.GuildName} is registered in the statistics system");
        return false;
    }
}
