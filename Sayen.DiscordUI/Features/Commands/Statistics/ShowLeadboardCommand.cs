using Discord.Interactions;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Domain.Common.Models;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Sayen.DiscordUI.Features.Embeds.Statistics;
using Serilog;

namespace Sayen.DiscordUI.Features.Commands.Statistics;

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
