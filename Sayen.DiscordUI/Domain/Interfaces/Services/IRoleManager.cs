using Sayen.DiscordUI.Domain.Common.Entities;

namespace Sayen.DiscordUI.Domain.Interfaces.Services;

public interface IRoleManager
{
    Task<IResult<bool>> RemoveUserRoleAsync(ulong userId, ulong roleId);
    Task<IResult<bool>> ChangeUserRoleAsync(ulong userId, ulong roleId);
    Task<ICollectionResult<ServerRole>> GetRolesAsync();
}
