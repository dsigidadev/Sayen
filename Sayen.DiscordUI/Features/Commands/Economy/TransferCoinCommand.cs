using System.Net;
using Discord;
using Discord.Interactions;
using Refit;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Interfaces.Api;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Sayen.DiscordUI.Features.Embeds.Economy;
using Sayen.DiscordUI.Features.Embeds.Error;
using Sayen.DiscordUI.Resources;
using Serilog;

namespace Sayen.DiscordUI.Features.Commands.Economy;

public class TransferCoinCommand : Interaction
{
    private readonly ILogger _logger;
    private readonly IServerManagerApi _serverManagerApi;

    public TransferCoinCommand(
        IServerManagerApi serverManagerApi,
        ILogger logger)
    {
        _logger = logger;
        _serverManagerApi = serverManagerApi;
    }

    [SlashCommand("transfer", "Перевод HS Coin'ов другому пользователю 📨 ")]
    public async Task TransferAsync(
        [App.Attributes.Options("Получатель")] IUser reciever,
        [App.Attributes.Options("Количество монет")] decimal amount,
        [App.Attributes.Options("Доп. описание к переводу")] string description = null)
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
        try
        {
            DealParameters request = new(Context.User.Id, receiverId, amount, description);
            var dealResult = await _serverManagerApi.TransferCoinsAsync(request);
            var recieverGuildUser = Context.Guild.GetUser(receiverId);
            Embed embed = EmbedCreator.Create(new TransferResultEmbed(new()
            {
                Amount = amount,
                Receiver = recieverGuildUser,
                Sender = GuildUser,
                TransactionResult = dealResult
            }));

            await FollowupAsync(embed: embed);
        }
        catch (ApiException apiEx)
        {
            if (apiEx.StatusCode == HttpStatusCode.NotFound)
            {
                var notFoundEmbed = EmbedCreator.Create(
                    new BadRequestEmbed($"{DiscordMessages.WalletNotFound} {User.Id}"));
                await FollowupAsync(embed: notFoundEmbed);
            }
            else
            {
                _logger.Fatal($"{apiEx.StatusCode} {apiEx.Message}");
                await FollowupAsync($"{apiEx.Message}", ephemeral: true);
                return;
            }
        }
    }
}
