using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using HackerSpace.Bots.Sayen.DiscordUI;
using HackerSpace.Bots.Sayen.DiscordUI.Attributes;
using System.Text;

namespace HackerSpace.Bots.Sayen.DiscordUI.Embeds
{
    public class AboutMeEmbed : IEmbedCreator
    {
        private readonly IReadOnlyList<SlashCommandInfo> _commands;

        public AboutMeEmbed(IReadOnlyList<SlashCommandInfo> commands)
        {
            _commands = commands;
        }

        public Embed Create()
        {
            var embedBuilder = new EmbedBuilder()
            .WithColor(Color.DarkPurple);
            var orderedCommands = _commands
                .OrderBy(s => s.Module.SlashGroupName ?? s.Name)
                .ToList();

            foreach (var item in orderedCommands)
            {
                StringBuilder parameteres = new();

                if (item.Parameters.Any())
                {
                    foreach (var param in item.Parameters)
                    {
                        var attribute = param.Attributes?.FirstOrDefault();
                        if (attribute is null || attribute is not OptionsAttribute) continue;
                        var options = attribute as OptionsAttribute;
                        parameteres.Append($" `{param.Description} - {options.Title} {options.Description}` ");

                    }
                }

                var commandName = string.IsNullOrEmpty(item.Module.SlashGroupName)
                    ? $"/{item.Name}"
                    : $"/{item.Module.SlashGroupName} {item.Name}";
                embedBuilder.AddField(commandName, $"{item.Description} \n {parameteres.ToString()}");
            }
            return embedBuilder.Build();
        }
    }
}