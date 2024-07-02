namespace Sayen.DiscordUI.Domain.Common.Entities;

public record UserRegisterRequest(ulong UserId, string GlobalName, string GuildName, string AvatarUrl, ulong UserRoleId);
