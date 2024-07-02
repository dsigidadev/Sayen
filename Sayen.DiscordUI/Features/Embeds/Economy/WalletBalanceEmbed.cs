using Discord;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Utils;

namespace Sayen.DiscordUI.Features.Embeds.Economy;

internal class WalletBalanceEmbed : CustomEmbed
{
    private readonly IGuildUser _user;
    private readonly WalletDetails _walletDetails;

    public WalletBalanceEmbed(IGuildUser user, WalletDetails walletDetails)
    {
        _user = user;
        _walletDetails = walletDetails;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder();
        var lastTransaction = _walletDetails.Transactions.LastOrDefault();

        var embed = embedBuilder.WithAuthor(_user.DisplayName, _user.GetAvatarUrl())
        .WithTitle($" :credit_card: ID: || {_walletDetails.Id} ||")
            .WithDescription($"> Доступно средств - **{_walletDetails.Amount:F2}**  {Emote.Parse(GuildUtils.CoinEmote)}")
            .WithColor(GuildUtils.TealColor)
            .WithFields(CreateField(
                    $" {GetInboxIcon(lastTransaction?.ItsWriteOff ?? true)}  Последняя транзакция: ",
                    $"{lastTransaction?.Description ?? "Пусто, так что скорее получи свои первые монеты :star_struck: "}"))
            .Build();

        return embed;
    }

    private string GetInboxIcon(bool isWriteOf)
        => isWriteOf ? ":outbox_tray:" : ":inbox_tray:";
}
