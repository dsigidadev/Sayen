namespace Sayen.DiscordUI.Domain.Common.Enums;

[Flags]
public enum ItemProperties
{
    None = 0,
    IsUnique = 1 << 0,  // 0001
    IsSellable = 1 << 1, // 0010
    IsTradeable = 1 << 2, // 0100
}