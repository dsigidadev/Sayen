using System.Net;
using Discord.Interactions;
using Refit;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Domain.Interfaces.Api;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Sayen.DiscordUI.Features.Embeds.Economy;
using Sayen.DiscordUI.Features.Embeds.Error;
using Sayen.DiscordUI.Resources;
using Serilog;

namespace Sayen.DiscordUI.Features.Commands.Economy;

public class ShowBalanceCommand : Interaction
{
    private readonly ILogger _logger;
    private readonly IServerManagerApi _serverManagerApi;

    public ShowBalanceCommand(
        IServerManagerApi serverManagerApi, 
        ILogger logger)
    {
        _logger = logger;
        _serverManagerApi = serverManagerApi;
    }

    [SlashCommand("balance", "Вывести информацию о криптокошельке 🪙")]
    public async Task Handle()
    {
        await DeferAsync();
        try
        {
            var walletDetails = await _serverManagerApi.GetWalletByIdAsync((long)User.Id);
            var walletEmbed = EmbedCreator.Create(new WalletBalanceEmbed(GuildUser, walletDetails));
            await FollowupAsync(embed: walletEmbed);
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
                await FollowupAsync($"{apiEx.Message}");
            }
        }
    }
}
