using Discord.Interactions;
using Sayen.DiscordUI.Common.Models;
using Sayen.DiscordUI.Embeds.Statistics;
using Sayen.DiscordUI.Features.Interfaces;
using Sayen.DiscordUI.SlashCommands;
using Serilog;

namespace Sayen.DiscordUI.Commands.Statistics;

public class ShowLeadboardCommand : Interaction
{
    private readonly IStatisticsDispatcher _statisticsDispatcher;
    private readonly ILogger _logger;

    public ShowLeadboardCommand(IStatisticsDispatcher statisticsDispatcher, ILogger logger)
    {
        _statisticsDispatcher = statisticsDispatcher;
        _logger = logger;
    }

    [SlashCommand("leadboard", "Вывести таблицу лидеров по очкам взлома 🏆")]
    public async Task Leadboard()
    {
        await DeferAsync(false);
        var result = await _statisticsDispatcher.GetUsersStatisticsAsync();
        if (!result.IsSuccess)
        {
            _logger.Information($"{result.ErrorMessage}");
            await FollowupAsync($"{result.ErrorMessage}");
            return;
        }

        var leadboardWithIndex = result
            .Payload
            .OrderByDescending(s => s.AnountOfXp)
            .Select((s, index) => new UserPlace(index + 1, s));
        var currentUserStatistics = leadboardWithIndex
            .Where(item => item.User.UserId == User.Id)
            .FirstOrDefault();

        var embed = EmbedCreator.Create(new LeadboardEmbed(leadboardWithIndex, currentUserStatistics));

        await FollowupAsync(embed: embed);
    }
}
