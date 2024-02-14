using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.Bots.Sayen.DiscordUI.Features;

public interface IUserService
{
    Task<bool> RegisterNewUserAsync(ulong userId);
}
