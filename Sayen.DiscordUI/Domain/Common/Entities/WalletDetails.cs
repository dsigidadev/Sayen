namespace Sayen.DiscordUI.Domain.Common.Entities;

public record WalletDetails(
    ulong Id,
    decimal Amount,
    IReadOnlyCollection<TransactionData> Transactions);

public record TransactionData
    (ulong Id, string Sender,
    decimal Amount, bool ItsWriteOff,
    string Type, string Description,
    DateTimeOffset CreatedDate);

