using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Interfaces;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Serilog;

namespace Sayen.DiscordUI.Domain.Services;

internal class StatisticsDispatcher : IStatisticsDispatcher
{
    private readonly IHttpRequestService _httpRequestService;
    private readonly ILogger _logger;

    public StatisticsDispatcher(IHttpRequestService httpRequestService, ILogger logger)
    {
        _httpRequestService = httpRequestService;
        _logger = logger;
    }

    public async Task<ICollectionResult<UserStatistics>> GetUsersStatisticsAsync()
    {
        var response = await _httpRequestService
           .GetAsync<IEnumerable<UserStatistics>>($"/api/statistics");
        if (response.ErrorResponse is not null || response.Payload is null)
        {
            _logger.Fatal($"Ошибка на стороне сервера " +
                $"{response.ErrorResponse.ErrorReason} {response.ErrorResponse.StatusCode}");
            return CollectionResult<UserStatistics>.Fail(ErrorCodes.InternalServerError, "Ошибка на стороне сервера.");
        }

        return CollectionResult<UserStatistics>.Success(response.Payload);
    }

    public async Task<IResult<UserStatistics>> GetUserStatisticsByIdAsync(ulong userId)
    {
        var response = await _httpRequestService
            .GetAsync<UserStatistics>($"/api/statistics/{userId}");
        if (response.ErrorResponse?.StatusCode == 404)
        {
            return Result<UserStatistics>.Fail(ErrorCodes.UserNotFound, $"Пользователя {userId} не найден.");
        }
        if (response.ErrorResponse is not null || response.Payload is null)
        {
            _logger.Fatal($"Ошибка на стороне сервера " +
                $"{response.ErrorResponse.ErrorReason} {response.ErrorResponse.StatusCode}");
            return Result<UserStatistics>.Fail(ErrorCodes.InternalServerError, "Ошибка на стороне сервера.");
        }

        return Result<UserStatistics>.Success(response.Payload);
    }
}
