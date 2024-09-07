using Discord;
using Discord.Interactions;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Logging.Embeds;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Interfaces.Api;
using Sayen.DiscordUI.Features.Embeds;
using Sayen.DiscordUI.Features.Embeds.Error;
using Sayen.DiscordUI.Features.Embeds.Notifications;

namespace Sayen.DiscordUI.Features.Commands;

[Group("inventory", "Взаимодействие с инвентарем")]
public class InventoryCommands: Interaction
{
    public readonly InteractionService _interactionService;
    public readonly IServerManagerApi _serverManagerApi;
    
    public InventoryCommands(InteractionService interactionService, IServerManagerApi serverManagerApi)
        => (_interactionService, _serverManagerApi) = (interactionService, serverManagerApi);
    
    [SlashCommand("show", 
        "Отобразить предметы в инвентаре. При наличии параметра [USER] вывести инвентарь указанного пользователя (если доступен).")]
    public async Task Inventory(IUser user = null)
    {
        var neededUser = user is null ? User : user;
        var response = await _serverManagerApi.GetInventoryByIdAsync(neededUser.Id, 0, 10,0);
        if (!response.IsSuccess)
        {
            await RespondAsync(
                embed: EmbedCreator.Create(
                    new BadRequestEmbed("Ошибка при получении инвентаря")), ephemeral:true);
            return;
        }

        if (user is not null & response.Value.IsLocked)
        {
            await RespondAsync(
                embed: EmbedCreator.Create(
                    new BadRequestEmbed("Инвентарь пользователя скрыт")), ephemeral:true);
            return;
        }

        var inventory = response.Value;
        if (inventory.NumberOfItems == 0)
        {
            await RespondAsync(
                embed: EmbedCreator.Create(
                    new InventoryEmptyEmbed(inventory, neededUser)));
            return;
        }
        
        await RespondAsync(
            embed: EmbedCreator.Create(
                new InventoryViewEmbed(inventory, neededUser)));
    }
    
    [SlashCommand("lock", 
        "Скрывает инвентарь, чтобы другие пользователи не смогли в него посмотреть")]
    public async Task EchoSubcommand(Lock state)
    {
        var result = await _serverManagerApi.LockInventoryAsync(User.Id, Convert.ToBoolean(state));
        if (!result.IsSuccess)
        {
            await RespondAsync(
                embed: EmbedCreator.Create(
                    new BadRequestEmbed("Ошибка при выполнении запроса")), ephemeral:true);
            return;
        }
        await RespondAsync(embed: EmbedCreator.Create(new InventoryLockEmbed(state, User)), ephemeral:true);
    }
}

