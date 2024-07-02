namespace Sayen.DiscordUI.App.Utils.Options
{
    public class BotOptions
    {
        public string Token { get; set; }
        public ulong GuildId { get; set; }
        public ulong BotId { get; set; }
        public ulong LogChannelId { get; set; }
        public ulong NoticeChannelId { get; set; }
    }
}