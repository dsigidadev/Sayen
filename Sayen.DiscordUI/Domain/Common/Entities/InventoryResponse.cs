    using System.Text.Json.Serialization;
    using Newtonsoft.Json;
    using Sayen.DiscordUI.Domain.Common.Enums;

    public record Item(
        [property: JsonProperty("title")]
        [property: JsonPropertyName("title")] string Title,
        [property: JsonProperty("description")]
        [property: JsonPropertyName("description")] string Description,
        [property: JsonProperty("rarity")]
        [property: JsonPropertyName("rarity")] string Rarity,
        [property: JsonProperty("type")]
        [property: JsonPropertyName("type")] string Type,
        [property: JsonProperty("price")]
        [property: JsonPropertyName("price")] int Price,
        [property: JsonProperty("iconUrl")]
        [property: JsonPropertyName("iconUrl")] object IconUrl,
        [property: JsonProperty("properties")]
        [property: JsonPropertyName("properties")] ItemProperties Properties,
        [property: JsonProperty("count")]
        [property: JsonPropertyName("count")] int Count
    );

    public record Response<T>(
        [property: JsonProperty("isSuccess")]
        [property: JsonPropertyName("isSuccess")] bool IsSuccess,
        [property: JsonProperty("value")]
        [property: JsonPropertyName("value")] T Value,
        [property: JsonProperty("error")]
        [property: JsonPropertyName("error")] object Error
    );

    public record Slots(
        [property: JsonProperty("indexFrom")]
        [property: JsonPropertyName("indexFrom")] int IndexFrom,
        [property: JsonProperty("pageIndex")]
        [property: JsonPropertyName("pageIndex")] int PageIndex,
        [property: JsonProperty("pageSize")]
        [property: JsonPropertyName("pageSize")] int PageSize,
        [property: JsonProperty("totalCount")]
        [property: JsonPropertyName("totalCount")] int TotalCount,
        [property: JsonProperty("totalPages")]
        [property: JsonPropertyName("totalPages")] int TotalPages,
        [property: JsonProperty("items")]
        [property: JsonPropertyName("items")] IReadOnlyList<Item> Items,
        [property: JsonProperty("hasPreviousPage")]
        [property: JsonPropertyName("hasPreviousPage")] bool HasPreviousPage,
        [property: JsonProperty("hasNextPage")]
        [property: JsonPropertyName("hasNextPage")] bool HasNextPage
    );

    public record Inventory(
        [property: JsonProperty("inventoryId")]
        [property: JsonPropertyName("inventoryId")] long InventoryId,
        [property: JsonProperty("numberOfItems")]
        [property: JsonPropertyName("numberOfItems")] int NumberOfItems,
        [property: JsonProperty("capacity")]
        [property: JsonPropertyName("capacity")] int Capacity,
        [property: JsonProperty("isLocked")]
        [property: JsonPropertyName("isLocked")] bool IsLocked,
        [property: JsonProperty("slots")]
        [property: JsonPropertyName("slots")] Slots Slots
    );

