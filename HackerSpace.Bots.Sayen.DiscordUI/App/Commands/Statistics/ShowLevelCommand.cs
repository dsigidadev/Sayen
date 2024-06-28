using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Discord;
using Discord.Interactions;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Error;
using HackerSpace.Bots.Sayen.DiscordUI.Embeds.Statistics;
using HackerSpace.Bots.Sayen.DiscordUI.Entities;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using HackerSpace.Bots.Sayen.DiscordUI.Resources;
using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;
using Serilog;


namespace HackerSpace.Bots.Sayen.DiscordUI.Commands.Statistics;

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
                    new NotFoundEmbed($"{DiscordMessages.UserNotFound} {User.Id}"));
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

