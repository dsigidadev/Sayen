namespace Sayen.DiscordUI.Domain.Common.Settings;

public record ApiOptions
{
    public string Url { get; set; }
    public string Port {  get; set; }
    public string Key { get; set; }

    public static string API_KEY_VALUE => "x-api-key";
    public string BaseAddress => $"http://{Url}:{Port}/api";
}
