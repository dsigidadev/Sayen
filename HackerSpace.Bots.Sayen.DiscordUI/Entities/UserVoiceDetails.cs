using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.Bots.Sayen.DiscordUI.Entities;

public class UserVoiceDetails
{
    public ulong UserId { get; set; }
    public TimeSpan TotalTime => EntryDate - DateTimeOffset.Now;
    public DateTimeOffset EntryDate { get; set; }
}
