using Discord;
using Discord.Interactions;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Sayen.DiscordUI.Features.Embeds;

namespace Sayen.DiscordUI.Features.Commands;

public class RolesCommand : Interaction
{
    public readonly IRoleManager _roleManager;

    public RolesCommand(IRoleManager roleManager)
        => _roleManager = roleManager;

    [SlashCommand("roles", "Вывести роли за уровень 🤖")]
    [DefaultMemberPermissions(GuildPermission.Administrator)]
    public async Task About()
        => await RespondAsync(string.Join(',', (await _roleManager.GetRolesAsync()).Payload));
}