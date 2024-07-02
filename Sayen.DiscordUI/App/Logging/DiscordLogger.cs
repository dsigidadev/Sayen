using Discord.WebSocket;
using Microsoft.Extensions.Options;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Logging.Embeds;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.App.Utils.Options;

namespace Sayen.DiscordUI.App.Logging
{
    internal enum LogType
    {
        Error,
        Info,
        Warning,
        Debug,
        Critical
    }

    internal class DiscordLogger : IDiscordLogger
    {
        private readonly BotOptions _botOptions;
        private readonly DiscordSocketClient _discordClient;


        public DiscordLogger
            (DiscordSocketClient discordClient, IOptions<BotOptions> options)
                => (_discordClient, _botOptions) = (discordClient, options.Value);

        public async Task LogWarningAsync(string message, string description = null, Exception exception = null)
        => await SendMessageAsync(LogType.Critical, message, description, exception);

        public async Task LogDebugAsync(string message, string description = null, Exception exception = null)
        => await SendMessageAsync(LogType.Debug, message, description, exception);

        public async Task LogErrorAsync(string message, string description = null, Exception exception = null)
        => await SendMessageAsync(LogType.Error, message, description, exception);

        public async Task LogInfoAsync(string message, string description = null, Exception exception = null)
            => await SendMessageAsync(LogType.Info, message, description, exception);

        private async Task SendMessageAsync
            (LogType type,
            string message,
            string description = null,
            Exception exception = null)
        {
            var exsist = CheckingForChannelId();
            if (!exsist) return;
            var channel = await GetChannel();
            var embed = type switch
            {
                LogType.Error => EmbedCreator.Create(new ErrorEmbed(message, exception, description)),
                LogType.Info => EmbedCreator.Create(new InfoEmbed(message, exception, description)),
                LogType.Debug => EmbedCreator.Create(new DebugEmbed(message, exception, description)),
                _ => EmbedCreator.Create(new WarningEmbed(message, exception, description))
            };

            await channel.SendMessageAsync(embed: embed);
        }

        private async ValueTask<ISocketMessageChannel> GetChannel()
        {
            var channel = await _discordClient.GetChannelAsync(_botOptions.LogChannelId);
            var socketChannel = channel as ISocketMessageChannel;
            if (socketChannel is null) throw new ArgumentException("Error when receiving a channel for logging");
            return socketChannel;
        }

        private bool CheckingForChannelId()
        {
            var channelId = _botOptions.LogChannelId;
            return channelId != 0;
        }
    }
}