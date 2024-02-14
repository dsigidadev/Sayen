using Discord;

namespace HackerSpace.Bots.Sayen.DiscordUI
{
    public static class EmbedCreator
    {
        public static Embed Create(IEmbedCreator embedCreator)
        {
            return embedCreator.Create();
        }

        public static Embed BadRequest(string message)
        {
            throw new NotImplementedException();
        }

        public static Embed Warning
            (string message, string description = null, Exception ex = null)
        {
            throw new NotImplementedException();
        }

        public static Embed Error
            (string message, string description = null, Exception ex = null)
        {
            throw new NotImplementedException();
        }
    }
}