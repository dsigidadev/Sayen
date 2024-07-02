namespace Sayen.DiscordUI.Common.Entities;

public record UserRegisterRequest(ulong UserId, string GlobalName, string GuildName, string AvatarUrl, ulong UserRoleId);
