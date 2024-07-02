using System.Net;
using Microsoft.Extensions.Options;
using Refit;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Common.Enums;
using Sayen.DiscordUI.Domain.Common.Settings;
using Sayen.DiscordUI.Domain.Interfaces;
using Sayen.DiscordUI.Domain.Interfaces.Api;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Serilog;

namespace Sayen.DiscordUI.Domain.Services;

public class WalletService : IWallerService
{
    private readonly IHttpRequestService _httpRequestService;
    private readonly ILogger _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ApiOptions _apiOptions;
    private readonly IServerManagerApi _serverManagerApi;

    public WalletService(
        IHttpClientFactory httpClientFactory,
        IHttpRequestService httpRequestService,
        IOptions<ApiOptions> options,
        ILogger logger,
        IServerManagerApi serverManagerApi)
    {
        _httpRequestService = httpRequestService;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _apiOptions = options.Value;
        _serverManagerApi = serverManagerApi;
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
        try
        {
            var walletDetails = await _serverManagerApi.GetWalletByIdAsync((long)id);
            return Result<WalletDetails>.Success(walletDetails);
        }
        catch (ApiException apiEx)
        {
            if (apiEx.StatusCode == HttpStatusCode.NotFound)
            {
                return Result<WalletDetails>.Fail(
                    ErrorCodes.WalletNotFound,
                    $"Кошелек пользователя {id} не найден.");
            }
            _logger.Fatal($"{apiEx.StatusCode} {apiEx.Message}");
            return Result<WalletDetails>.Fail(
                ErrorCodes.InternalServerError, apiEx.Message);
        }
    }
}
