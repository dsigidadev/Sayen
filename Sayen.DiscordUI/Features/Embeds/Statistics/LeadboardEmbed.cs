using System.Text;
using Discord;
using Sayen.DiscordUI.Domain.Common.Models;
using Sayen.DiscordUI.Domain.Common.Utils;

namespace Sayen.DiscordUI.Features.Embeds.Statistics;

internal class LeadboardEmbed : CustomEmbed
{
    private readonly IEnumerable<UserPlace> _userStatistics;
    private readonly UserPlace _currentUser;

    public LeadboardEmbed(
        IEnumerable<UserPlace> userStatistics,
        UserPlace currentUser = null)
    {
        _userStatistics = userStatistics;
        _currentUser = currentUser;
    }

    public override Embed Create()
    {
        var embedBuilder = new EmbedBuilder();
        var embed = embedBuilder
            .WithTitle($"👑 Таблица лидеров")
        .WithColor(GuildUtils.PurpleColor);

        var usersLines = CreateUserStatisticsLineToEmbed(_userStatistics, _currentUser?.Place ?? 0);

        if (_currentUser is not null && _currentUser.Place > 10)
        {
            usersLines += $"\n....\n#{_currentUser.Place} - {MentionUtils.MentionUser(_currentUser.User.UserId)} " +
                $"| ({_currentUser.User.Level}) | - `{_currentUser.User.AnountOfXp} ОВ`";
        }

        embed.WithDescription(usersLines);

        return embed.Build();
    }

    private string CreateUserStatisticsLineToEmbed
        (IEnumerable<UserPlace> userStatistics, int indexOfCurrentUser)
    {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (var user in userStatistics)
        {
            if (user.Place > 10) break;
            string place = user.Place switch
            {
                1 => ":first_place:",
                2 => ":second_place:",
                3 => ":third_place:",
                _ => $"#{user.Place}"
            };

            if (indexOfCurrentUser == user.Place)
            {
                stringBuilder.AppendLine($"{place} - __{MentionUtils.MentionUser(user.User.UserId)}__ " +
                    $"| ({user.User.Level}) | - `{user.User.AnountOfXp} ОВ`");
                continue;
            }
            stringBuilder.AppendLine($"{place} - {MentionUtils.MentionUser(user.User.UserId)} " +
                $"| ({user.User.Level}) | - `{user.User.AnountOfXp} ОВ`");
        }
        return stringBuilder.ToString();
    }
}
