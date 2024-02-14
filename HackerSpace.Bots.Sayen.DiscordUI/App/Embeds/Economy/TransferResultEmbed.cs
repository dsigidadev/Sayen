using Discord;
using HackerSpace.Bots.Sayen.DiscordUI.Common.Models;

namespace HackerSpace.Bots.Sayen.DiscordUI.Embeds.Economy;

internal class TransferResultEmbed : CustomEmbed
{
    private readonly TransferDetails _transferDetails;

    public TransferResultEmbed(TransferDetails transferDetails)
    {
        _transferDetails = transferDetails;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder();

        var transferDescription = _transferDetails.TransactionResult.Status ?
        $"Пользователю {_transferDetails.Receiver.DisplayName} начислено  " +
        $"`{_transferDetails.Amount:F2}` {Emote.Parse(GuildUtils.CoinEmote)}"
        : $"{_transferDetails.TransactionResult.Message}";

        var embedColor = _transferDetails.TransactionResult.Status ? GuildUtils.TealColor : GuildUtils.PurpleColor;
        Embed embed = embedBuilder.WithAuthor($"{_transferDetails.Sender.DisplayName}", _transferDetails.Sender.GetAvatarUrl())
        .WithThumbnailUrl(_transferDetails.Receiver.GetAvatarUrl())
            .WithTitle($"Перевод прошел {GetTransferStatus(_transferDetails.TransactionResult.Status)}")
            .WithDescription(transferDescription)
            .WithColor(embedColor)
            .WithFooter(
            new EmbedFooterBuilder().WithText("Время транзакции:"))
            .WithTimestamp(_transferDetails.TransactionResult.Created.ToLocalTime())
            .Build();
        return embed;
    }

    private string GetTransferStatus(bool status)
       => status ? "успешно" : "неудачно";
}
