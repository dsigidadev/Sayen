namespace HackerSpace.Bots.Sayen.DiscordUI.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Parameter, Inherited = false)]
    public class OptionsAttribute : Attribute
    {
        public OptionsAttribute(string title, string description = null)
        {
            Title = title;
            Description = description;
        }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }
}