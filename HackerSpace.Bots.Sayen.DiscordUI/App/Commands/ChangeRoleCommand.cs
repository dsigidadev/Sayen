using Discord;
using Discord.Interactions;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;

namespace HackerSpace.Bots.Sayen.DiscordUI.App.Commands;

public enum OppType
{
    Remove,
    Change
}

public class ChangeRoleCommand : Interaction
{
    private readonly IRoleManager _roleManager;

    public ChangeRoleCommand(IRoleManager roleManager)
    {
        _roleManager = roleManager;
    }

    [SlashCommand("change-role", "Вывести возможности бота 🤖")]
    public async Task About(IUser user, IRole newRole, OppType type )
    {
        if(type == OppType.Remove) 
        {
            await _roleManager.RemoveUserRoleAsync(user.Id, newRole.Id);
        }
        else 
            await _roleManager.ChangeUserRoleAsync(user.Id, newRole.Id);
        await RespondAsync("поменял");
    }
}
