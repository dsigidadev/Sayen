namespace Sayen.DiscordUI.Domain.Common.Models;

public record TransactionDetails(
    ulong WalletId,
    string Description,
    decimal Amount,
    bool ItsWriteOff,
    DateTimeOffset TimeOfEvent,
    ulong From);
