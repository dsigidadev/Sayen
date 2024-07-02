using Discord;
using Sayen.DiscordUI.Domain.Common.Entities;

namespace Sayen.DiscordUI.Domain.Common.Models;

public record TransferDetails
{
    public IGuildUser Sender { get; set; }
    public IGuildUser Receiver { get; set; }
    public decimal Amount { get; set; }
    public DealResult TransactionResult { get; set; }
}
