namespace HackerSpace.Bots.Sayen.Application.Settings;

public record ApiOptions
{
    public string Url { get; set; }
    public string Port {  get; set; }
    public string Key { get; set; }

    public string BaseAddress => $"http://{Url}:{Port}/api";
}
