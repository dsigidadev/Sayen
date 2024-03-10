using Discord;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI.App.Core.Notifications.Events;
using HackerSpace.Bots.Sayen.DiscordUI.Entities;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;
using Microsoft.Extensions.Options;

namespace HackerSpace.Bots.Sayen.DiscordUI.App.Handlers;

public class UserUpdatedHandler : INotificationHandler<GuildMemberUpdateEvent>
{
    private readonly IRoleManager _roleManager;
    private readonly DiscordSocketClient _client;
    private readonly BotOptions _botOptions;
    public UserUpdatedHandler(
        IRoleManager roleManager, 
        DiscordSocketClient client, 
        IOptions<BotOptions> botOptions)
    {
        _roleManager = roleManager;
        _client = client;
        _botOptions = botOptions.Value;
    }

    public async Task HandleAsync(GuildMemberUpdateEvent @event)
    {
        var oldState = await @event.OldState.GetOrDownloadAsync();
        var roles = await _roleManager.GetRolesAsync();
        var newRole = @event.NewState.Roles.Except(oldState.Roles).FirstOrDefault();

        if (newRole is null)
            return;

        var containsNewRole = roles.Payload.Where(r => r.Id == newRole.Id).FirstOrDefault();

        if (containsNewRole is null)
            return;

        var channel = _client.GetChannel(_botOptions.NoticeChannelId) as ISocketMessageChannel;
        if(newRole.Id == roles.Payload?.OrderBy(r => r.Level)?.FirstOrDefault()?.Id)
        {
            return;
        }
            await channel
                .SendMessageAsync(
                    $"{MentionUtils.MentionUser(@event.NewState.Id)} поздравляем, теперь ты `{newRole.Name}` ");
    }
}
