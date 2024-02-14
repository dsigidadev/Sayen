using Discord;
using Discord.Interactions;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Error;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Statistics;
using HackerSpace.Bots.Sayen.DiscordUI.Entities;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using HackerSpace.Bots.Sayen.DiscordUI.Resources;
using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;
using Serilog;


namespace HackerSpace.Bots.Sayen.DiscordUI.Commands.Statistics;

public class ShowLevelCommand : Interaction
{
    private readonly IStatisticsDispatcher _statisticsDispatcher;
    private readonly ILogger _logger;

    public ShowLevelCommand(IStatisticsDispatcher statisticsDispatcher, ILogger logger)
    {
        _statisticsDispatcher = statisticsDispatcher;
        _logger = logger;
    }

    [SlashCommand("level", "Ваша статистика по уровню 🪪 ")]
    public async Task Level()
    {
        await DeferAsync(false);
        var result = await _statisticsDispatcher.GetUserStatisticsByIdAsync(User.Id);
        if (!result.IsSuccess)
        {
            _logger.Information($"{result.ErrorMessage}");
            if (result.ErrorCode == ErrorCodes.UserNotFound)
            {
                var notFoundEmbed = EmbedCreator.Create(
                    new NotFoundEmbed($"{DiscordMessages.UserNotFound} {User.Id}"));
                await FollowupAsync(embed: notFoundEmbed);
                return;
            }
            else
            {
                await FollowupAsync($"{result.ErrorMessage}");
                return;
            }
        }

        Embed embed = EmbedCreator.Create(
            new LevelEmbed(GuildUser, result.Payload));
        await FollowupAsync(embed: embed);
    }
}

