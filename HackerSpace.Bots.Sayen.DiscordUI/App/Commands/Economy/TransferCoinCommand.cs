using Discord;
using Discord.Commands;
using Discord.Interactions;
using HackerSpace.Bots.Sayen.DiscordUI.Attributes;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Economy;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Error;
using HackerSpace.Bots.Sayen.DiscordUI.Entities;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using HackerSpace.Bots.Sayen.DiscordUI.Resources;
using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;
using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.Commands.Economy;

public class TransferCoinCommand : Interaction
{
    private readonly IWallerService _wallerService;
    private readonly ILogger _logger;

    public TransferCoinCommand(IWallerService wallerService, ILogger logger)
    {
        _wallerService = wallerService;
        _logger = logger;
    }

    [SlashCommand("transfer", "Перевод HS Coin'ов другому пользователю 📨 ")]
    public async Task Transfer(
        [Options("Пользователь через @")] IUser reciever,
        [Options("Количество монет")] decimal amount,
        [Options("Доп. описание к переводу")] string description = null)
    {
        if (amount <= 0)
        {
            await RespondAsync($"Сумма перевода не может быть меньше или равняться нулю", ephemeral: true);
            return;
        }

        if (description == null)
            description = $"Перевод пользователю {reciever.Username}";
        var receiverId = reciever.Id;
        await DeferAsync(false);

        DealParameters request = new(Context.User.Id, receiverId, amount, description);
        var result = await _wallerService.CreateTransferAsync(request);
        if (!result.IsSuccess)
        {
            _logger.Information($"{result.ErrorMessage}");
            if (result.ErrorCode == ErrorCodes.WalletNotFound)
            {
                var notFoundEmbed = EmbedCreator.Create(new NotFoundEmbed($"{DiscordMessages.WalletNotFound} {User.Id}"));
                await FollowupAsync(embed: notFoundEmbed);
                return;
            }
            else
            {
                await FollowupAsync($"{result.ErrorMessage}", ephemeral: true);
                return;
            }
        }
        var recieverGuildUser = Context.Guild.GetUser(receiverId);
        Embed embed = EmbedCreator.Create(new TransferResultEmbed(new()
        {
            Amount = amount,
            Receiver = recieverGuildUser,
            Sender = GuildUser,
            TransactionResult = result.Payload
        }));

        await FollowupAsync(embed: embed);
    }
}
