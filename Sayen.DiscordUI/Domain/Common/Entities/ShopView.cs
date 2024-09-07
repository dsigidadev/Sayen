using System.Text.Json.Serialization;

namespace Sayen.DiscordUI.Domain.Common.Entities;

public record Item(
    [property: JsonPropertyName("storeId")] int StoreId,
    [property: JsonPropertyName("itemInformatons")] ItemInformatons ItemInformatons,
    [property: JsonPropertyName("additionalDescription")] string AdditionalDescription,
    [property: JsonPropertyName("price")] double Price,
    [property: JsonPropertyName("purchaseQuantity")] int PurchaseQuantity,
    [property: JsonPropertyName("quantity")] int Quantity,
    [property: JsonPropertyName("period")] Period Period,
    [property: JsonPropertyName("limitation")] string Limitation
);

public record ItemInformatons(
    [property: JsonPropertyName("id")] long Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("iconUrl")] string IconUrl,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("rarity")] int Rarity,
    [property: JsonPropertyName("sellingPrice")] double SellingPrice,
    [property: JsonPropertyName("canBeSold")] bool CanBeSold
);

public record Period(
    [property: JsonPropertyName("start")] DateTime Start,
    [property: JsonPropertyName("end")] DateTime End
);

public record ShopView(
    [property: JsonPropertyName("pageIndex")] int PageIndex,
    [property: JsonPropertyName("pageSize")] int PageSize,
    [property: JsonPropertyName("totalCount")] int TotalCount,
    [property: JsonPropertyName("totalPages")] int TotalPages,
    [property: JsonPropertyName("indexFrom")] int IndexFrom,
    [property: JsonPropertyName("items")] IReadOnlyList<Item> Items,
    [property: JsonPropertyName("hasPreviousPage")] bool HasPreviousPage,
    [property: JsonPropertyName("hasNextPage")] bool HasNextPage
);