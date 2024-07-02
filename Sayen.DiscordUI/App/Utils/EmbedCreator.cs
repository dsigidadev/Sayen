using Discord;
using Sayen.DiscordUI.App.Abstractions;

namespace Sayen.DiscordUI.App.Utils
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