using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;
using RainbowLights.API.Enums;
using RainbowLights.Core;
using UnityEngine;

namespace RainbowLights.Internal
{
    public class EventManager
    {
        private static MainConfig _config => MainPlugin.Instance.Config;
        private static CoroutineHandle _handle;

        public static void OjSendingValidCommand(SendingValidCommandEventArgs ev)
        {
            if (ev.Command.Command == "roundrestart")
                Timing.KillCoroutines(_handle);
        }

        private static readonly List<Color> Colors = new()
        {
            Color.HSVToRGB(0.00f, 1f, 1f),
            Color.HSVToRGB(0.08f, 1f, 1f),
            Color.HSVToRGB(0.16f, 1f, 1f),
            Color.HSVToRGB(0.33f, 1f, 1f),
            Color.HSVToRGB(0.50f, 1f, 1f),
            Color.HSVToRGB(0.66f, 1f, 1f),
            Color.HSVToRGB(0.80f, 1f, 1f)
        };

        public static void RainbowHandler(bool state, RainbowMode mode = RainbowMode.Sync, ZoneType zone = ZoneType.Unspecified)
        {
            if (state)
            {
                ResetAllRooms();
                _handle = Timing.RunCoroutine(RainbowRoutine(mode, zone));
            }
            else
            {
                Timing.KillCoroutines(_handle);
                ResetAllRooms();
            }
        }

        private static IEnumerator<float> RainbowRoutine(RainbowMode mode, ZoneType zone)
        {
            while (!Round.IsEnded)
            {
                if (Warhead.IsInProgress)
                {
                    yield return Timing.WaitForSeconds(1f);
                    continue;
                }

                foreach (var color in Colors)
                {
                    if (Warhead.IsInProgress)
                        break;

                    if (mode == RainbowMode.Sync)
                    {
                        foreach (var room in Room.List)
                        {
                            if (room != null && !room.AreLightsOff)
                                room.Color = color;
                        }
                    }
                    else if (mode == RainbowMode.Zone)
                    {
                        foreach (var room in Room.List.Where(x => x != null && x.Zone == zone && !x.AreLightsOff))
                        {
                            room.Color = color;
                        }
                    }
                    yield return Timing.WaitForSeconds(_config.Interval);
                }
            }
        }

        public static void ResetAllRooms()
        {
            foreach (Room room in Room.List)
            {
                room?.ResetColor();
            }
        }
    }
}