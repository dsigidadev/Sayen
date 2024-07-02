using Sayen.DiscordUI.Domain.Common.Entities;

namespace Sayen.DiscordUI.Domain.Interfaces.Services;

public interface IWallerService
{
    Task<IResult<DealResult>> CreateTransferAsync(DealParameters parameters);
    Task<IResult<WalletDetails>> GetWalletByIdAsync(ulong id);
}
