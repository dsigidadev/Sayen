using Sayen.DiscordUI;
using Sayen.DiscordUI.Definitions;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using Refit;
using Sayen.DiscordUI.App;
using Sayen.DiscordUI.Domain.BackgoundServices;
using Sayen.DiscordUI.Domain.Common.Settings;
using Sayen.DiscordUI.Domain.Hubs;
using Sayen.DiscordUI.Domain.Interfaces.Api;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Sayen.DiscordUI.Domain.Services;
using Serilog;



var discordBuilder = new DiscordSharpzBuilder();

using var host
   = Host.CreateDefaultBuilder(args)
   .ConfigureHostConfiguration(config =>
   {
       var enviroment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
       var configName = $"appsettings.{enviroment}.json";
       config.SetBasePath(Directory.GetCurrentDirectory());
       config.AddConfiguration(new ConfigurationBuilder()
            .AddCommandLine(args)
            .AddJsonFile(configName, false, true)
            .AddEnvironmentVariables()
            .Build());
   })
   .ConfigureLogging(logging => logging.ClearProviders())
   .UseSerilog((context, configuration) =>
   {
       configuration.ReadFrom.Configuration(context.Configuration);
   })
   .ConfigureServices((context, services) =>
   {
       services.AddOptions<ApiOptions>().BindConfiguration(nameof(ApiOptions));
       
       services.AddTransient<IHttpRequestService, HttpRequestService>();
       services.AddTransient<IWallerService, WalletService>();
       services.AddTransient<IStatisticsDispatcher, StatisticsDispatcher>();
       services.AddTransient<IUserService, UserService>();

       services.AddQuartz(options =>
       {
           options.UseMicrosoftDependencyInjectionJobFactory();

           var jobKey = JobKey.Create(nameof(VoiceChatBackgroundService));
           options.AddJob<VoiceChatBackgroundService>(jobKey)
                   .AddTrigger(trigger =>
                   {
                       trigger.ForJob(jobKey)
                               .WithSimpleSchedule(schdule =>
                                 schdule.WithIntervalInMinutes(1).RepeatForever());
                   });
       });
       services.AddQuartzHostedService(config =>
       {
           config.WaitForJobsToComplete = true;
       });

       services.AddSingleton<IHubConnection<NotificationHub>, NotificationHub>(provider =>
       {
           var apiOptions = provider.GetRequiredService<IOptionsMonitor<ApiOptions>>();
           var notificationConnection = new HubConnectionBuilder().WithUrl($"{apiOptions.CurrentValue.BaseAddress}/notifications", config =>
           {
               config.Headers.Add("x-api-key", apiOptions.CurrentValue.Key);
           }).WithAutomaticReconnect().Build();
           var notifyHub = new NotificationHub(notificationConnection);
           return notifyHub;
       });

       services.AddTransient<IRoleManager, RoleManager>();
       services.AddSingleton<IHubConnection<MonitoringHub>, MonitoringHub>(provider =>
       {
           var apiOptions = provider.GetRequiredService<IOptionsMonitor<ApiOptions>>();
           var monitoringConnection = new HubConnectionBuilder().WithUrl($"{apiOptions.CurrentValue.BaseAddress}/monitoring", config =>
           {
               config.Headers.Add("x-api-key", apiOptions.CurrentValue.Key);
           }).WithAutomaticReconnect().Build();
           var monitorHub = new MonitoringHub(monitoringConnection);
           return monitorHub;
       });

       services.AddHttpClient();
       services.AddRefitClient<IServerManagerApi>()
           .ConfigureHttpClient((services, client)
               =>
           {
               var apiOptions = services.GetRequiredService<IOptions<ApiOptions>>().Value;
               client.BaseAddress = new Uri(apiOptions.BaseAddress);
               client.DefaultRequestHeaders.Add(ApiOptions.API_KEY_VALUE, apiOptions.Key);
           });

       services.AddSingleton<HttpClient>(s =>
       {
           var httpClient = new HttpClient();
           var apiOptions = s.GetRequiredService<IOptions<ApiOptions>>();
           httpClient.BaseAddress = new Uri($"{apiOptions.Value.BaseAddress}");
           httpClient.DefaultRequestHeaders.Add("x-api-key", apiOptions.Value.Key);
           return httpClient;
       });
       services.AddMemoryCache();
       discordBuilder
           .AddServices(context.Configuration, services)
           .UseNotifications(services);
   })
   .Build();

var discordBot = discordBuilder.Build(host.Services);

await discordBot.InitInteraction();

discordBot.UseNotifications();
discordBot.UseMonitoring();
discordBot.UseMessageHandlers();
discordBot.UseUserHandlers();
discordBot.UseVoiceStateHandlers();
discordBot.UseGuildTracker();

await discordBot.StartAsync();
await host.RunAsync();



