using Refit;
using Sayen.DiscordUI.Domain.Common.Entities;

namespace Sayen.DiscordUI.Domain.Interfaces.Api;

public interface IServerManagerApi
{
    [Get("/wallet?id={id}&transactionCount=1")]
    Task<WalletDetails> GetWalletByIdAsync(long id);

    [Post("/wallet/transfer")]
    Task<DealResult> TransferCoinsAsync([Body] DealParameters parameters);

    [Get("/roles?fromCache=true")]
    Task<IEnumerable<ServerRole>> GetServerRolesAsync();
}