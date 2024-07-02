using Sayen.DiscordUI.Domain.Common.Entities;

namespace Sayen.DiscordUI.Domain.Interfaces.Services;

public interface IStatisticsDispatcher
{
    Task<IResult<UserStatistics>> GetUserStatisticsByIdAsync(ulong userId);
    Task<ICollectionResult<UserStatistics>> GetUsersStatisticsAsync();
}
