namespace Sayen.DiscordUI.Domain.Interfaces.Services;

public interface IUserService
{
    Task<bool> RegisterNewUserAsync(ulong userId);
}
