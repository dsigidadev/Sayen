namespace Sayen.DiscordUI.Domain.Common.Utils;

public static class RareUtils
{
    public static string GetRarityIcon(string value)
        => value.ToLower() switch
        {
            "uncommon" => ":green_circle:",
            "epic" => ":purple_circle:",
            "rare" => ":orange_circle:",
            _ => ":white_circle: "
        };
}