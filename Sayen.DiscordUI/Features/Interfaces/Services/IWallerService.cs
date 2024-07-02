using Sayen.DiscordUI.Common.Entities;

namespace Sayen.DiscordUI.Features.Interfaces;

public interface IWallerService
{
    Task<IResult<DealResult>> CreateTransferAsync(DealParameters parameters);
    Task<IResult<WalletDetails>> GetWalletByIdAsync(ulong id);
}
