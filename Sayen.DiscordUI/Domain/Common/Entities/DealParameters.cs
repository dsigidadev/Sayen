namespace Sayen.DiscordUI.Domain.Common.Entities;

public record DealParameters(ulong Sender, ulong Receiver, decimal Amount, string Description);
