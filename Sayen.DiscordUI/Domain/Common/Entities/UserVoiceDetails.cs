namespace Sayen.DiscordUI.Domain.Common.Entities;

public class UserVoiceDetails
{
    public ulong UserId { get; set; }
    public TimeSpan TotalTime => EntryDate - DateTimeOffset.Now;
    public DateTimeOffset EntryDate { get; set; }
}
