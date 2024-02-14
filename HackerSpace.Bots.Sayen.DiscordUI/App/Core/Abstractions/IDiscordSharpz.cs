using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;

namespace HackerSpace.Bots.Sayen.DiscordUI
{
    public interface IDiscordSharpz
    {
        public IConfiguration Configuration { get; }
        public IServiceProvider ServiceProvider { get; }
        public DiscordSocketClient Client { get; }
        public InteractionService InteractionService { get; }
        public BotOptions Options { get; }

        Task InitInteraction();
        Task StartAsync();
        Task StopAsync();
        void UseVoiceStateHandlers();
        void UseUserHandlers();
        void UseGuildTracker();
        void UseMessageHandlers();
    }
}