using System;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Loader;
using RainbowLights.Internal;

namespace RainbowLights.Core
{
    public class MainPlugin : Plugin<MainConfig>
    {
        public static MainPlugin Instance { get; private set; }
        
        public override string Author => "TeknoRanger1";
        public override string Name => "RainbowLightsSystem";
        public override Version Version { get; } = new(1, 0, 0, 0);
        public override Version RequiredExiledVersion => Loader.Version;
        public override PluginPriority Priority => PluginPriority.Low;

        public override void OnEnabled()
        {
            Instance = this;
            Exiled.Events.Handlers.Player.SendingValidCommand += EventManager.OjSendingValidCommand;
            Log.Info($"\n<======== {Name.ToUpper()} ========>\n- Author: {Author}\n- Version: {Version}\n- Exiled: {RequiredExiledVersion}\n<================================");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Instance = null;
            Exiled.Events.Handlers.Player.SendingValidCommand -= EventManager.OjSendingValidCommand;
            base.OnDisabled();
        }
    }
}