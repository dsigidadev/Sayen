using System.Text;
using Discord;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Utils;

namespace Sayen.DiscordUI.Features.Embeds.Statistics;

internal class LevelEmbed : CustomEmbed
{
    private readonly IGuildUser _user;
    private readonly UserStatistics _userStatistics;

    public LevelEmbed(IGuildUser user, UserStatistics userStatistics)
    {
        _user = user;
        _userStatistics = userStatistics;
    }

    public override Embed Create()
    {
        var percentage =
           CalculateThePercentageOfExperienceCompletion
           (_userStatistics.MinLimit,
           _userStatistics.MaxLimit,
           _userStatistics.AnountOfXp);
        var embedBuilder = new EmbedBuilder();
        return embedBuilder
            .WithThumbnailUrl(_user.GetAvatarUrl())
            .WithTitle($"{_userStatistics.RoleIconUrl} {_userStatistics.UserRole} {_user.DisplayName}")
            .WithDescription($"\nУровень взлома " +
            $"**{_userStatistics.Level}-й** \n > `{_userStatistics.AnountOfXp}/{_userStatistics.MaxLimit} ОВ.` " +
            $"\n> {GetLineOfExperience(percentage)}")
            .WithColor(GuildUtils.PurpleColor)
            .WithFooter(
            new EmbedFooterBuilder().WithText("Последнее обновление"))
                .WithTimestamp(_userStatistics.RecentExperience.ToLocalTime())
                .Build();
    }

    /// <summary>
    /// Calculate the percantage of expirience
    /// </summary>
    /// <param name="min">Min level limit</param>
    /// <param name="max">Max level limit</param>
    /// <param name="userXp">Current user exp</param>
    /// <param name="userLvl">Current user lvl</param>
    /// <returns></returns>
    private int CalculateThePercentageOfExperienceCompletion
        (int min, int max, uint userXp)
    {
        var needLevel = max - min;
        if (needLevel == 0)
            return 0;

        var currentExpWithinLevel = userXp - min;
        return (int)currentExpWithinLevel * 10 / needLevel;
    }

    /// <summary>
    /// Generates a level fill scale
    /// </summary>
    /// <param name="percentage">Fill percentage</param>
    /// <returns></returns>
    private string GetLineOfExperience(int percentage)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 10; i++)
        {
            if (i < percentage)
            {
                sb.Append("\U0001f7e9");
                continue;
            }
            sb.Append(":red_square:");
        }
        return sb.ToString();
    }
}
