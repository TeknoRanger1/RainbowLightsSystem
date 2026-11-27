using System;
using System.Diagnostics.CodeAnalysis;
using CommandSystem;
using Exiled.API.Enums;
using Exiled.Permissions.Extensions;
using RainbowLights.API.Enums;
using RainbowLights.Core;

namespace RainbowLights.Internal.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class RainbowLights : ICommand
    {
        public string Command => "rainbowlights";
        
        public string[] Aliases { get; } = { "rwl" };
        public string Description => $"Main command for RainbowLightsSystem [Permission: {MainPlugin.Instance.Config.Permission}]";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, [UnscopedRef] out string response)
        {
            if (!sender.CheckPermission(MainPlugin.Instance.Config.Permission))
            {
                response = $"Error: You don't have permission ({MainPlugin.Instance.Config.Permission}).";
                return false;
            }

            if (arguments.Count < 1 || !int.TryParse(arguments.At(0), out int stateInt) || (stateInt != 0 && stateInt != 1))
            {
                response = "Usage: rwl <0:Off | 1:On> <0:Sync | 1:Zone> [Zone (only if mode = 1)]";
                return false;
            }
            if (stateInt == 0)
            {
                EventManager.RainbowHandler(false);
                response = "Success: State[Off]";
                return true;
            }

            if (arguments.Count < 2 || !int.TryParse(arguments.At(1), out int modeInt) || (modeInt != 0 && modeInt != 1))
            {
                response = "Error: Specify mode. | Usage: rwl 1 <0:Sync | 1:Zone> [Zone]";
                return false;
            }

            RainbowMode mode = modeInt == 1 ? RainbowMode.Zone : RainbowMode.Sync;
            ZoneType zone = ZoneType.Unspecified;

            if (mode == RainbowMode.Zone)
            {
                if (arguments.Count < 3 || !Enum.TryParse(arguments.At(2), true, out zone) || zone == ZoneType.Unspecified)
                {
                    response = "Error: Specify a valid Zone (LightContainment, HeavyContainment, Entrance, Surface).";
                    return false;
                }
            }

            EventManager.RainbowHandler(true, mode, zone);
            response = mode == RainbowMode.Zone
                ? $"Success: State[On] | RainbowMode[Zone] | Zone[{zone}]."
                : "Success: State[On] | RainbowMode[Sync]";
            return true;
        }
    }
}