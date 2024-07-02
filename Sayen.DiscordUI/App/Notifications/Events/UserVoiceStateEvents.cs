using Sayen.DiscordUI.App.Common.Models;

namespace Sayen.DiscordUI.App.Notifications.Events
{
    public record UserHasLeftTheVoiceChannelEvent(UserVoiceState StateInfo) : IEvent;

    public record UserHasEnteredTheVoiceChannelEvent(UserVoiceState StateInfo) : IEvent;

    public record UserHasGoneIntoVoiceChannelEvent(UserVoiceState StateInfo) : IEvent;
}