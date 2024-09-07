using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Discord;
using Discord.Interactions;
using Sayen.DiscordUI.App.Abstractions;
using Sayen.DiscordUI.App.Utils;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Sayen.DiscordUI.Features.Embeds.Error;
using Sayen.DiscordUI.Features.Embeds.Statistics;
using Sayen.DiscordUI.Resources;
using Serilog;

namespace Sayen.DiscordUI.Features.Commands.Statistics;

public class ShowLevelCommand : Interaction
{
    private readonly IStatisticsDispatcher _statisticsDispatcher;
    private readonly ILogger _logger;
    private IHttpClientFactory _httpClientFactory;

    public ShowLevelCommand(IStatisticsDispatcher statisticsDispatcher, ILogger logger, IHttpClientFactory httpClientFactory)
    {
        _statisticsDispatcher = statisticsDispatcher;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    [SlashCommand("level", "Ваша статистика по уровню 🪪 ")]
    public async Task Level()
    {
        await DeferAsync(false);
        var result = await _statisticsDispatcher.GetUserStatisticsByIdAsync(User.Id);
        if (!result.IsSuccess)
        {
            _logger.Information($"{result.ErrorMessage}");
            if (result.ErrorCode == ErrorCodes.UserNotFound)
            {
                var notFoundEmbed = EmbedCreator.Create(
                    new BadRequestEmbed($"{DiscordMessages.UserNotFound} {User.Id}"));
                await FollowupAsync(embed: notFoundEmbed);
                return;
            }
            else
            {
                await FollowupAsync($"{result.ErrorMessage}");
                return;
            }
        }

        // var image = await GetImageFromApi(result.Payload);
        // if (string.IsNullOrEmpty(image))
        // {
        //     Embed embed = EmbedCreator.Create(
        //         new LevelEmbed(GuildUser, result.Payload));
        //     await FollowupAsync(embed: embed);
        //     return;
        // }
        // await FollowupAsync(text: image);
        Embed embed = EmbedCreator.Create(
            new LevelEmbed(GuildUser, result.Payload));
        await FollowupAsync(embed: embed);
   
    }

    private async Task<string> GetImageFromApi(UserStatistics userStatistics)
    {
        using HttpClient client = _httpClientFactory.CreateClient();

        try
        {
            UserStatInfo userData = new()
            {
                UserId = (long)User.Id,
                Username = User.GlobalName,
                UserAvatar = User.GetAvatarUrl() ?? string.Empty,
                UserRole = userStatistics.UserRole,
                AmountOfXp = (int)userStatistics.AnountOfXp,
                Level = (int)userStatistics.Level,
                MinLimit = userStatistics.MinLimit,
                MaxLimit = userStatistics.MaxLimit
            };
            
            var jsonData = JsonSerializer.Serialize(userData);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("http://94.228.114.215:5000/api/statistics-card", content);
            //var response = await client.PostAsync("http://localhost:8080/api/statistics-card", content);

            // Обработка ответа
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("POST-запрос выполнен успешно.");
                var str = await response.Content.ReadAsStringAsync();
                return str.Trim('"');
            }
            else
            {
                var message = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка при выполнении POST-запроса: {response.StatusCode}");
                return string.Empty;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return string.Empty;
        }
    }
    
    public class UserStatInfo
    {
        [JsonPropertyName("userId")]
        public long UserId { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("userAvatar")]
        public string UserAvatar { get; set; }

        [JsonPropertyName("userRole")]
        public string UserRole { get; set; }

        [JsonPropertyName("amountOfXp")]
        public int AmountOfXp { get; set; }

        [JsonPropertyName("level")]
        public int Level { get; set; }

        [JsonPropertyName("minLimit")]
        public int MinLimit { get; set; }

        [JsonPropertyName("maxLimit")]
        public int MaxLimit { get; set; }
    }
}

