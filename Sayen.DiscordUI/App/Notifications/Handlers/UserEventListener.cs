using Discord.WebSocket;
using Sayen.DiscordUI.App.Notifications.Events;
using Serilog;

namespace Sayen.DiscordUI.App.Notifications.Handlers;

internal class UserEventListener : EventListener
{
    public UserEventListener
        (IPublisher publisher, ILogger logger) : base(publisher, logger) { }

    public Task UserVoiceStateUpdated(SocketUser user, SocketVoiceState oldState, SocketVoiceState newState)
    {
        if (newState.IsStreaming || oldState.IsStreaming) return Task.CompletedTask;
        if (user is not SocketGuildUser) Logger.Fatal("Не удалось скастить пользователя в (серверного)");
        var guildUser = user as SocketGuildUser;

        _ = Task.Run(async () =>
        {
            if (oldState.VoiceChannel != null && newState.VoiceChannel != null)
            {
                await Publisher.PublishAsync(new UserHasGoneIntoVoiceChannelEvent(new(guildUser!, oldState, newState)));
                Logger.Information($"{user.Username} перешел в голосовой канала {newState.VoiceChannel.Name}");
                return;
            }
            else if (oldState.VoiceChannel != null)
            {
                await Publisher.PublishAsync(new UserHasLeftTheVoiceChannelEvent(new(guildUser!, oldState, newState)));
                Logger.Information($"{user.Username} вышел с голосового канала {oldState.VoiceChannel.Name}");
                return;
            }
            else if (newState.VoiceChannel != null)
            {
                await Publisher.PublishAsync(new UserHasEnteredTheVoiceChannelEvent(new(guildUser!, oldState, newState)));
                Logger.Information($"{user.Username} зашел в голосовой канала {newState.VoiceChannel.Name}");
                return;
            }
        });

        return Task.CompletedTask;
    }

    internal Task UserJoined(SocketGuildUser user)
    {
        _ = Task.Run(async () =>
        {
            Logger.Information($"Пользователь {user.GlobalName} зашел в гильдию");
            await Publisher.PublishAsync(new UserJoinedEvent(user));
        });

        return Task.CompletedTask;
    }

    internal Task UserLeft(SocketGuild guild, SocketUser user)
    {
        _ = Task.Run(async () =>
        {
            Logger.Information($"Пользователь {user.GlobalName} вышел с гильдии {guild.Name}");
            await Publisher.PublishAsync(new UserLeftEvent(guild, user));
        });

        return Task.CompletedTask;
    }

    internal Task UserCommandExecuted(SocketUserCommand user)
    {
        _ = Task.Run(async () =>
        {
            Logger.Information($"Пользователь {user.User.Username} вызвал команду {user.CommandName}");
            await Publisher.PublishAsync(new UserCommandExecutedEvent(user));
        });

        return Task.CompletedTask;
    }
}