namespace HackerSpace.Bots.Sayen.DiscordUI.Entities;

public record UserRegisterRequest(ulong UserId, string GlobalName, string GuildName, string AvatarUrl, ulong UserRoleId);
