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

    [Get("/store?pageNumber={pageNumber}&pageSize={pageSize}")]
    Task<ShopView> GetPagedShopAsync(int pageNumber = 0, int pageSize = 10);
    
    [Get("/inventory?inventoryId={id}&pageIndex={pageIndex}&pageSize={pageSize}&indexFrom={indexFrom}&external={external}")]
    Task<Response<Inventory>> GetInventoryByIdAsync(ulong id, int pageIndex, int pageSize, int indexFrom, bool external = false);
    
    [Put("/inventory/lock/{inventoryId}?state={state}")]
    Task<Response<ulong>> LockInventoryAsync(ulong inventoryId, bool state);
    
    [Post("/user")]
    Task<ulong> RegisterAsync([Body] UserRegisterRequest register);
}