using HackerSpace.Bots.Sayen.DiscordUI.Entities;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;

public interface IWallerService
{
    Task<IResult<DealResult>> CreateTransferAsync(DealParameters parameters);
    Task<IResult<WalletDetails>> GetWalletByIdAsync(ulong id);
}
