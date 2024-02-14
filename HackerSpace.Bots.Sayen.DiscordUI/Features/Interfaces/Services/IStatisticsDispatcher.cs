using HackerSpace.Bots.Sayen.DiscordUI.Entities;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;

public interface IStatisticsDispatcher
{
    Task<IResult<UserStatistics>> GetUserStatisticsByIdAsync(ulong userId);
    Task<ICollectionResult<UserStatistics>> GetUsersStatisticsAsync();
}
