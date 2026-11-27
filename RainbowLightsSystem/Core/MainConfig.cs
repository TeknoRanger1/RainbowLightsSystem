using System.Collections.Generic;
using Exiled.API.Interfaces;
using UnityEngine;

namespace RainbowLights.Core
{
    public class MainConfig :IConfig
    {
        public bool IsEnabled { get; set; }
        public bool Debug { get; set; }

        public PlayerPermissions Permission { get; set; } = PlayerPermissions.FacilityManagement;
        public float Interval { get; set; }
    }
}