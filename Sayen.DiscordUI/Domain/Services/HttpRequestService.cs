using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Sayen.DiscordUI.Domain.Common.Entities;
using Sayen.DiscordUI.Domain.Interfaces.Services;
using Serilog;

namespace Sayen.DiscordUI.Domain.Services;

public class HttpRequestService : IHttpRequestService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;

    public HttpRequestService(HttpClient httpClient, ILogger logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IHttpResponse<TData>> GetAsync<TData>(string url)
    {
        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            if (result.StatusCode == 321) { }//Регистрация юзера;                    
            _logger.Error(
                $"Ошибка {result.StatusCode} при выполнении " +
                $"GET запроса по адрессу {url} причина {result.ErrorReason}");
            return new HttpResponse<TData>() { ErrorResponse = result, Payload = default };
        }
        var data = await response.Content.ReadFromJsonAsync<TData>();
        return new HttpResponse<TData>() { ErrorResponse = null, Payload = data };
    }

    public async Task<IHttpResponse<TData>> PostAsync<TData, TBodyData>(string url, TBodyData data)
    {
        try
        {
            using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, $"/api/{url}");
            string requestData = JsonSerializer.Serialize(data);
            httpRequestMessage.Content = new StringContent(requestData, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.SendAsync(httpRequestMessage);
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadFromJsonAsync<TData>();
                _logger.Information($"Успешный POST запрос по адресу {url}.");
                return new HttpResponse<TData>()
                {
                    ErrorResponse = null,
                    Payload = responseContent
                };
            }
            var errorInfo = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            _logger.Error($"Ошибка при выполнении POST запроса {errorInfo.StatusCode} по адресу {url}. " +
                $"Ошибка {errorInfo.ErrorReason}");
            return new HttpResponse<TData>()
            {
                ErrorResponse = errorInfo,
                Payload = default
            };
        }       
        catch (Exception ex)
        {
            _logger.Fatal($"Ошибка при выполнении POST запроса {ex.Message}");
            return new HttpResponse<TData>()
            {
                ErrorResponse = new ErrorResponse(0, ex.Message),
                Payload = default(TData)
            };
        }      
    }
}
