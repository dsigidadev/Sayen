using Discord;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI.Entities;

namespace HackerSpace.Bots.Sayen.DiscordUI.Common.Models;

public record TransferDetails
{
    public IGuildUser Sender { get; set; }
    public IGuildUser Receiver { get; set; }
    public decimal Amount { get; set; }
    public DealResult TransactionResult { get; set; }
}
