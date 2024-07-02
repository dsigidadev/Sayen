using Discord.Interactions;
using Sayen.DiscordUI.Common.Enums;
using Sayen.DiscordUI.Embeds;
using Sayen.DiscordUI.Embeds.Economy;
using Sayen.DiscordUI.Embeds.Error;
using Sayen.DiscordUI.Features.Interfaces;
using Sayen.DiscordUI.Resources;
using Sayen.DiscordUI.SlashCommands;
using Serilog;

namespace Sayen.DiscordUI.Commands.Economy;

public class ShowBalanceCommand : Interaction
{
    private readonly IWallerService _wallerService;
    private readonly ILogger _logger;

    public ShowBalanceCommand(IWallerService wallerService, ILogger logger)
    {
        _wallerService = wallerService;
        _logger = logger;
    }

    [SlashCommand("balance", "Вывести информацию о криптокошельке 🪙")]
    public async Task Blance()
    {
        await DeferAsync();
        var result = await _wallerService.GetWalletByIdAsync(User.Id);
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
                await FollowupAsync($"{result.ErrorMessage}");
                return;
            }
        }
        var walletEmbed = EmbedCreator.Create(new WalletBalanceEmbed(GuildUser, result.Payload));
        await FollowupAsync(embed: walletEmbed);
    }
}
