namespace HackerSpace.Bots.Sayen.DiscordUI.Notifications
{
    public record UserHasLeftTheVoiceChannelEvent(UserVoiceState StateInfo) : IEvent;

    public record UserHasEnteredTheVoiceChannelEvent(UserVoiceState StateInfo) : IEvent;

    public record UserHasGoneIntoVoiceChannelEvent(UserVoiceState StateInfo) : IEvent;
}