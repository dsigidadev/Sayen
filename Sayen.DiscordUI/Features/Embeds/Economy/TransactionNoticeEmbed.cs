using Discord;
using Sayen.DiscordUI.Domain.Common.Models;
using Sayen.DiscordUI.Domain.Common.Utils;

namespace Sayen.DiscordUI.Features.Embeds.Economy;

internal class TransactionNoticeEmbed : CustomEmbed
{
    private readonly IGuildUser _sender;
    private readonly IGuildUser _reciever;
    private readonly TransactionDetails _transactionDetails;

    public TransactionNoticeEmbed(
        IGuildUser sender, 
        IGuildUser reciever, 
        TransactionDetails transactionDetails)
    {
        _sender = sender;
        _reciever = reciever;
        _transactionDetails = transactionDetails;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder();
        var transferType = _transactionDetails.ItsWriteOff ? "С вашего счета было списано" : "На ваш счет поступило";
        var description = $"Описание 📨 : `{_transactionDetails.Description}`";
        embedBuilder
        .WithDescription($"{GetInboxIcon(_transactionDetails.ItsWriteOff)} {transferType} **{_transactionDetails.Amount:F2}**  {Emote.Parse(GuildUtils.CoinEmote)}." +
        $"\n{description}")
        .WithColor(GetColor(_transactionDetails.ItsWriteOff))
        .Build();

        if (_transactionDetails.ItsWriteOff)
            embedBuilder.WithAuthor(_sender.DisplayName, _sender.GetAvatarUrl());
        else
            embedBuilder.WithAuthor(_reciever.DisplayName, _reciever.GetAvatarUrl());

        return embedBuilder.Build();
    }

    private Color GetColor(bool isWriteOf)
        => isWriteOf ? Color.Red : Color.Green;

    private string GetInboxIcon(bool isWriteOf)
        => isWriteOf ? ":outbox_tray:" : ":inbox_tray:";
}
