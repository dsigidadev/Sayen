using Discord;

namespace Sayen.DiscordUI.Domain.Common.Utils;

public static class GuildUtils
{
    public static string GetUsername(IUser user)
        => user is IGuildUser ? ((IGuildUser)user).DisplayName : user.GlobalName;

    public static string GetUserAvatar(IUser user)
        => user is IGuildUser ? ((IGuildUser)user).GetDisplayAvatarUrl() : user.GetDefaultAvatarUrl();

    public static string CoinEmote => "<a:HSCoin:1155535287598977065>";
    public static string LoadEmote => "<a:gifgivecom1:1142483398422696026>";

    public static Color PurpleColor => new Color(238, 85, 241);
    public static Color TealColor => new Color(57, 238, 221);
}
