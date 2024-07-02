namespace Sayen.DiscordUI.Common.Entities;

public record DealParameters(ulong Sender, ulong Receiver, decimal Amount, string Description);
