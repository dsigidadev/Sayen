using Sayen.DiscordUI.Common.Entities;

namespace Sayen.DiscordUI.Features.Interfaces;

public interface IStatisticsDispatcher
{
    Task<IResult<UserStatistics>> GetUserStatisticsByIdAsync(ulong userId);
    Task<ICollectionResult<UserStatistics>> GetUsersStatisticsAsync();
}
