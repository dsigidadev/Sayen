using HackerSpace.Bots.Sayen.DiscordUI.Entities;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;

public interface IRoleManager
{
    Task<IResult<bool>> RemoveUserRoleAsync(ulong userId, ulong roleId);
    Task<IResult<bool>> ChangeUserRoleAsync(ulong userId, ulong roleId);
    Task<ICollectionResult<ServerRole>> GetRolesAsync();
}
