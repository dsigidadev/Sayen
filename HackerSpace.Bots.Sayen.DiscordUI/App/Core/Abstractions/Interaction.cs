using Discord;
using Discord.Interactions;
using Discord.WebSocket;

namespace HackerSpace.Bots.Sayen.DiscordUI.SlashCommands
{
    public class Interaction
        : InteractionModuleBase<SocketInteractionContext>
    {
        public IUser User => Context.User;
        public IGuildUser GuildUser => ((Discord.WebSocket.SocketGuildUser)Context.User);
        public string UserMention => Context.User.Mention;
    }

    public class ButtonInteraction
        : InteractionModuleBase<SocketInteractionContext<SocketMessageComponent>>
    {
        public IUser User => Context.User;
        public IGuildUser GuildUser => ((Discord.WebSocket.SocketGuildUser)Context.User);
        public string UserMention => Context.User.Mention;
    }

}