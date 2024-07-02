using System.Net.Http.Json;
using HackerSpace.Bots.Sayen.Application.Settings;
using HackerSpace.Bots.Sayen.DiscordUI.Entities;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Services;

public class WalletService : IWallerService
{
    private readonly IHttpRequestService _httpRequestService;
    private readonly ILogger _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ApiOptions _apiOptions;

    public WalletService(
        IHttpClientFactory httpClientFactory,
        IHttpRequestService httpRequestService,
        IOptions<ApiOptions> options,
        ILogger logger)
    {
        _httpRequestService = httpRequestService;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _apiOptions = options.Value;
    }

    public async Task<IResult<DealResult>> CreateTransferAsync(DealParameters parameters)
    {
        var response = await _httpRequestService
            .PostAsync<DealResult, DealParameters>($"wallet/transfer", parameters);
        if (response.ErrorResponse?.StatusCode == 404)
        {
            return Result<DealResult>.Fail(
                ErrorCodes.WalletNotFound,
                $"Кошелек пользователя не найден.");
        }
        if (response.ErrorResponse is not null || response.Payload is null)
        {
            _logger.Fatal($"Ошибка на стороне сервера " +
                $"{response.ErrorResponse.ErrorReason} " +
                $"{response.ErrorResponse.StatusCode}");
            return Result<DealResult>.Fail(ErrorCodes.InternalServerError,
                "Ошибка на стороне сервера.");
        }

        return Result<DealResult>.Success(response.Payload);
    }

    public async Task<IResult<WalletDetails>> GetWalletByIdAsync(ulong id)
    {
        using HttpClient client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add(ApiOptions.API_KEY_VALUE, _apiOptions.Key);
        var response = await client
            .GetAsync(
                $"{_apiOptions.BaseAddress}/wallet?id={id}&transactionCount=1");
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            if(result.StatusCode == 404)
                return Result<WalletDetails>.Fail(
                    ErrorCodes.WalletNotFound,
                    $"Кошелек пользователя {id} не найден.");
            _logger.Fatal($"Ошибка на стороне сервера " +
                          $"{result.ErrorReason} {result.StatusCode}");
            return Result<WalletDetails>.Fail(ErrorCodes.InternalServerError, "Ошибка на стороне сервера.");
        }
        var data = await response.Content.ReadFromJsonAsync<WalletDetails>();
        return Result<WalletDetails>.Success(data);
       
    }
}
