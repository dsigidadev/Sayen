using Discord;
using Discord.WebSocket;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Caching.Memory;
using Quartz;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Hubs;
using Serilog;

namespace Sayen.DiscordUI.Domain.BackgoundServices;

public class VoiceChatBackgroundService : IJob
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger _logger;
    private readonly IHubConnection<MonitoringHub> _connection;
    private readonly List<Task> _sendStatisticsTasks;
    private readonly DiscordSocketClient _client;

    public VoiceChatBackgroundService(
        IMemoryCache memoryCache,
        ILogger logger,
        IHubConnection<MonitoringHub> connection,
        DiscordSocketClient client)
    {
        _memoryCache = memoryCache;
        _logger = logger;
        _connection = connection;
        _sendStatisticsTasks = new();
        _client = client;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.Information($"Сработал сервис по отслеживанию людей в канале {DateTimeOffset.UtcNow.ToLocalTime()}");
            var voiceCacheExsist = _memoryCache.TryGetValue("Voice", out Dictionary<ulong, UserVoiceDetails> voiceDetails);
            var channels = GetChannels();
            if (channels is null) return;
            var users = GetUsersFromChannels(channels);
            if (users is null || users.Count() <= 0) return;

            CreateIfNotExsist();

            var userDetails = UpdateUserList(users);
            foreach (var userVoiceDetails in userDetails)
            {
                _logger.Information($"Выдаем пользователю {userVoiceDetails.UserId} опыт за голосовой канал {DateTimeOffset.UtcNow.ToLocalTime()}");
                _sendStatisticsTasks.Add(_connection
                   .Hub
                   .InvokeAsync("SendStatisticsAsync", new UpdatedStatistics(userVoiceDetails.UserId, 10)));
            }
            await Task.WhenAll(_sendStatisticsTasks);
        }
        catch (OperationCanceledException)
        {
            _logger.Error($"Timed Hosted Service is stopping. {DateTimeOffset.UtcNow.ToLocalTime()}");
        }
    }

    private IEnumerable<UserVoiceDetails> UpdateUserList(IEnumerable<SocketGuildUser> users)
    {
        var isExsist = _memoryCache.TryGetValue("Voice", out Dictionary<ulong, UserVoiceDetails> voiceState);
        if (!isExsist) return Enumerable.Empty<UserVoiceDetails>();
        var userForGivving = new List<UserVoiceDetails>();
        voiceState.Keys.Except(users.Select(u => u.Id)).ToList();
        foreach (var user in users)
        {
            if (user.IsMuted || user.IsBot || user.IsSelfMuted || user.IsSelfDeafened)
            {
                _logger.Information($"{user.DisplayName} был в муте и не получает опыт");
                continue;
            }
            var userInCache = voiceState.TryGetValue(user.Id, out var userFromChache);
            if (userInCache)
            {
                if (userFromChache.EntryDate.AddMinutes(4) < DateTimeOffset.UtcNow)
                {
                    userFromChache.EntryDate = DateTimeOffset.Now;
                    userForGivving.Add(userFromChache);
                    _logger.Information($"Update {user.Id} time {DateTimeOffset.UtcNow.ToLocalTime()}");
                }
            }
            else
            {
                _logger.Information($"Create new info about user voice state {DateTimeOffset.UtcNow.ToLocalTime()}");
                var newUser = new UserVoiceDetails()
                {
                    UserId = user.Id,
                    EntryDate = DateTimeOffset.UtcNow,
                };
                voiceState.Add(user.Id, newUser);
                userForGivving.Add(newUser);
            }
        }
        return userForGivving;
    }

    private void CreateIfNotExsist()
    {
        var voiceCacheExsist = _memoryCache.TryGetValue("Voice", out Dictionary<ulong, UserVoiceDetails> voiceDetails);
        if (!voiceCacheExsist)
        {
            _logger.Information($"Create new collections {DateTimeOffset.UtcNow.ToLocalTime()}");
            voiceDetails = new Dictionary<ulong, UserVoiceDetails>();
            _memoryCache.Set("Voice", voiceDetails);
        }
    }

    private IEnumerable<SocketVoiceChannel>? GetChannels()
    {
        return _client.Guilds.FirstOrDefault()?
            .Channels.Where(c => c.GetChannelType() == ChannelType.Voice)
            .Cast<SocketVoiceChannel>()
            .ToList();
    }

    private IEnumerable<SocketGuildUser> GetUsersFromChannels(IEnumerable<SocketVoiceChannel> channels)
        => channels.Where(c => c.ConnectedUsers.Any()).Select(c => c.ConnectedUsers).SelectMany(s => s);
}

