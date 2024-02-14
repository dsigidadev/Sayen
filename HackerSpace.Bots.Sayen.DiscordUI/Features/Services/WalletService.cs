using HackerSpace.Bots.Sayen.DiscordUI.Entities;
using HackerSpace.Bots.Sayen.DiscordUI.Features.Interfaces;
using Serilog;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features.Services;

public class WalletService : IWallerService
{
    private readonly IHttpRequestService _httpRequestService;
    private readonly ILogger _logger;

    public WalletService(
        IHttpRequestService httpRequestService,
        ILogger logger)
    {
        _httpRequestService = httpRequestService;
        _logger = logger;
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
        var response = await _httpRequestService
            .GetAsync<WalletDetails>($"wallet?id={id}&transactionCount=1");
        if (response.ErrorResponse?.StatusCode == 404)
        {
            return Result<WalletDetails>.Fail(ErrorCodes.WalletNotFound, $"Кошелек пользователя {id} не найден.");
        }
        if (response.ErrorResponse is not null || response.Payload is null)
        {
            _logger.Fatal($"Ошибка на стороне сервера " +
                $"{response.ErrorResponse.ErrorReason} {response.ErrorResponse.StatusCode}");
            return Result<WalletDetails>.Fail(ErrorCodes.InternalServerError, "Ошибка на стороне сервера.");
        }
        return Result<WalletDetails>.Success(response.Payload);
    }
}
