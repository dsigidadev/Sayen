using System.Reflection;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Notifications;
using Sayen.DiscordUI.App.Notifications.Handlers;
using Sayen.DiscordUI.App.Utils.Options;
using Serilog;

namespace Sayen.DiscordUI.App
{
    public sealed class DiscordSharpz : IDiscordSharpz
    {
        private ILogger _logger => ServiceProvider.GetRequiredService<ILogger>();
        private readonly string? _token;

        private IPublisher _publisher => ServiceProvider.GetRequiredService<IPublisher>();

        public DiscordSharpz
            (
            IServiceProvider serviceProvider,
            string token = null)
        {
            ServiceProvider = serviceProvider;
            _token = Options.Token;
        }

        public IConfiguration Configuration => ServiceProvider.GetRequiredService<IConfiguration>();
        public IServiceProvider ServiceProvider { get; private set; }
        public DiscordSocketClient Client => ServiceProvider.GetRequiredService<DiscordSocketClient>();
        public InteractionService InteractionService => ServiceProvider.GetRequiredService<InteractionService>();
        public BotOptions Options
            => ServiceProvider.GetRequiredService<IOptions<BotOptions>>().Value;

        public async Task InitInteraction()
        {
            _logger.Information("Регистрируем обработчик команд и сервис взаимодействия");
            await InteractionService.AddModulesAsync(Assembly.GetExecutingAssembly(), ServiceProvider);
            Client.InteractionCreated += HandleInteraction;
            InteractionService.SlashCommandExecuted += SlashCommandExecuted;

            Client.ButtonExecuted += async (interaction) =>
            {
                var ctx = new SocketInteractionContext<SocketMessageComponent>(Client, interaction);
                await InteractionService.ExecuteCommandAsync(ctx, ServiceProvider);
            };
        }

        public void UseVoiceStateHandlers()
        {
            _logger.Information("Подключаем обработчик трекинга событий голосового канала");
            var handler = ServiceProvider.GetRequiredService<UserEventListener>();
            Client.UserVoiceStateUpdated += handler.UserVoiceStateUpdated;
        }


        public void UseUserHandlers()
        {
            _logger.Information("Подключаем обработчик пользовательских событий");
            var listener = ServiceProvider.GetRequiredService<UserEventListener>();
          
            Client.UserJoined += listener.UserJoined;
            Client.UserLeft += listener.UserLeft;
            Client.UserCommandExecuted += listener.UserCommandExecuted;
        }

        public void UseGuildTracker()
        {
            _logger.Information("Подключаем обработчик событий сервера");
            var listener = ServiceProvider.GetRequiredService<GuildMemberEventListener>();

            Client.GuildMemberUpdated += listener.GuildMemberUpdate;
        } 

        public void UseMessageHandlers()
        {
            _logger.Information("Подключаем обработчик событий сообщений");
            var listener = ServiceProvider.GetRequiredService<MessageEventListener>();

            Client.MessageReceived += listener.MessageReceived;
            Client.MessageDeleted += listener.MessageDeleted;
            Client.MessageUpdated += listener.MessageUpdated;
            Client.MessageCommandExecuted += listener.MessageCommandExecuted;
        }

        public async Task StartAsync()
        {
            Client.Ready += LaunchedAsync;
            await Client.LoginAsync(TokenType.Bot, _token ?? Options.Token);
            await Client.StartAsync();
            _logger.Information($"Приложение {Options.BotId} успешно запущенно");
        }

        public async Task StopAsync()
        {
            Client.Ready -= LaunchedAsync;
            await Client.LogoutAsync();
            await Client.StopAsync();
            await Client.DisposeAsync();
        }

        private async Task HandleInteraction(SocketInteraction arg)
        {
            try
            {
                var ctx = new SocketInteractionContext(Client, arg);
                await InteractionService.ExecuteCommandAsync(ctx, ServiceProvider);
            }
            catch (Exception ex)
            {
                if (arg.Type == InteractionType.ApplicationCommand)
                {
                    await arg.GetOriginalResponseAsync().ContinueWith(async (msg) => await msg.Result.DeleteAsync());
                }
            }
        }

        private async Task SlashCommandExecuted
            (SlashCommandInfo info,
            IInteractionContext context,
            Discord.Interactions.IResult result)
        {

            if (!result.IsSuccess)
            {
                switch (result.Error)
                {
                    case InteractionCommandError.UnmetPrecondition:
                        _logger.Error($"Unmet Precondition", result.ErrorReason);
                        break;
                    case InteractionCommandError.UnknownCommand:
                        _logger.Error("Unknown command");
                        break;
                    case InteractionCommandError.BadArgs:
                        _logger.Error("Invalid number or arguments");
                        break;
                    case InteractionCommandError.Exception:
                        _logger.Error($"Command exception {info.Name} {result.ErrorReason}", result.Error.Value);
                        break;
                    case InteractionCommandError.Unsuccessful:
                        _logger.Error("Command could not be executed");
                        break;
                    default:
                        break;
                }
            }
        }

        private async Task LaunchedAsync()
        {
            _logger.Information($"Регистрируем команды бота {Client.CurrentUser.Username}");
            await InteractionService.RegisterCommandsToGuildAsync(Options.GuildId);
        }
    }
}