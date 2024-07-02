using Discord;
using Discord.WebSocket;
using Sayen.DiscordUI.Common.Entities;

namespace Sayen.DiscordUI.Common.Models;

public record TransferDetails
{
    public IGuildUser Sender { get; set; }
    public IGuildUser Receiver { get; set; }
    public decimal Amount { get; set; }
    public DealResult TransactionResult { get; set; }
}
