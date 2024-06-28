//using Discord;
//using Discord.Commands;
//using Discord.Interactions;
//using HackerSpace.Bots.Sayen.DiscordUI.SlashCommands;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HackerSpace.Bots.Sayen.DiscordUI.Commands
//{
//    public class SelectSpawnerCommand : Interaction
//    {

//        [SlashCommand("spawner", "spawn select")]
//        public async Task Command()
//        {
//            var menuBuilder = new SelectMenuBuilder()
//                    .WithPlaceholder("Select an option")
//                    .WithCustomId("role_selection_132")
//                    .WithMinValues(1)
//                    .WithMaxValues(1)
//                    .AddOption("Option A", "opt-a", "Option B is lying!")
//                    .AddOption("Option B", "opt-b", "Option A is telling the truth!");

//            var builder = new ComponentBuilder()
//                .WithSelectMenu(menuBuilder);

//            await RespondAsync("Whos really lying?", components: builder.Build(), ephemeral: true);
//        }

//        [ComponentInteraction("role_selection_*")]
//        public async Task RoleSelection(string id, string[] selectedRoles)
//        {

//            await RespondAsync("Whos really lying?");
//        }
//    }
//}