using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI.App.Core.Notifications.Handlers;
using HackerSpace.Bots.Sayen.DiscordUI.Logger;
using HackerSpace.Bots.Sayen.DiscordUI.Logging;
using HackerSpace.Bots.Sayen.DiscordUI.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.Bots.Sayen.DiscordUI
{
    public class DiscordSharpzBuilder
    {
        private IServiceCollection _serviceCollection;
        private IConfiguration _config;
        private ILogger _logger;
        private string _token;

        public IServiceCollection Services => _serviceCollection;
        public IConfiguration Configuration => _config;

        public DiscordSharpzBuilder AddServices(IConfiguration configuration, IServiceCollection services)
        {
            var client = new DiscordSocketClient(new DiscordSocketConfig
            {
                AlwaysDownloadUsers = true,
                MessageCacheSize = 1024,
                DefaultRetryMode = RetryMode.AlwaysRetry,
                HandlerTimeout = 15,
                GatewayIntents = GatewayIntents.All,
            });

            var interactionService = new InteractionService(client);

            services.AddOptions<BotOptions>().BindConfiguration(nameof(BotOptions));
            services.AddSingleton<DiscordSocketClient>(client);
            services.AddSingleton(interactionService);
            services.AddTransient<IDiscordLogger, DiscordLogger>();

            return this;
        }

        public DiscordSharpzBuilder UseNotifications(IServiceCollection services)
        {
            var assemblyTypes =
               Assembly
               .GetExecutingAssembly()
               .GetTypes()
               .Where(type => type.GetInterfaces()
               .Any(i => i.IsGenericType && (i.GetGenericTypeDefinition() == typeof(INotificationHandler<>)))
               && !type.IsAbstract);

            foreach (var implmentationEvent in assemblyTypes)
            {
                var publishEvent = implmentationEvent.GetInterfaces().FirstOrDefault();
                services.AddTransient(publishEvent, implmentationEvent);
            }

            services.AddTransient<IPublisher>(s => new Publisher(s));
            services.AddSingleton<IDiscordLogger, DiscordLogger>();
            services.AddSingleton<MessageEventListener>();
            services.AddSingleton<UserEventListener>();
            services.AddSingleton<GuildMemberEventListener>();
            return this;
        }

        public DiscordSharpzBuilder WithToken(string token = null)
        {
            _token = token;
            return this;
        }

        public IDiscordSharpz Build(IServiceProvider serviceProvider)
        {
            return new DiscordSharpz(serviceProvider, _token);
        }

    }
}