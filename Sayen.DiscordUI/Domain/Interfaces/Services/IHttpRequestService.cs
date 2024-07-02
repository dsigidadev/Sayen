using Sayen.DiscordUI.Domain.Common.Entities;

namespace Sayen.DiscordUI.Domain.Interfaces.Services;

public interface IHttpResponse<TPayload>
{
    TPayload Payload { get; set; }
    ErrorResponse ErrorResponse { get; set; }
}

public record HttpResponse<TPayload> : IHttpResponse<TPayload>
{
    public TPayload Payload { get; set; }
    public ErrorResponse ErrorResponse { get; set; }
}

public interface IHttpRequestService
{
    Task<IHttpResponse<TData>> GetAsync<TData>(string url);
    Task<IHttpResponse<TData>> PostAsync<TData, TBodyData>(string url, TBodyData data);
}
