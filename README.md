# 🌈 RainbowLightsSystem

![Downloads](https://img.shields.io/github/downloads/TeknoRanger1/RainbowLightsSystem/total?style=flat-square&label=Downloads&color=7aa2f7)
![Views](https://komarev.com/ghpvc/?username=TeknoRanger1&repo=RainbowLightsSystem&label=Views&style=flat-square&color=bb9af7)
![Rating](https://img.shields.io/badge/Rating-4.9%20%2F%205.0-7dcfff?style=flat-square)

An **EXILED** plugin for *SCP: Secret Laboratory* that cycles facility lights through a rainbow color sequence via a single command.

Control the entire facility or target a specific zone, with configurable color cycle speed (`Interval`) and permission handling (`Permission`).

---

## ✨ Features

- **Sync Mode:** Cycles lights across the facility in sync.
- **Zone Mode:** Targets a specific `ZoneType` (such as `LightContainment`, `HeavyContainment`, `Entrance`, or `Surface`).
- **Smart State Checks:** Pauses updates while the Alpha Warhead is in progress, skips rooms with lights off (`AreLightsOff`), resets room colors cleanly when toggled off, and stops the active routine on `roundrestart`.
- **Configurable Permission & Speed:** Customize the required `PlayerPermissions` and cycle `Interval` in your config.

---

## 📦 Installation

1. Make sure you have **EXILED** installed on your *SCP: Secret Laboratory* server.
2. Download the latest `RainbowLightsSystem.dll` from the [Releases](../../releases) page.
3. Place `RainbowLightsSystem.dll` inside your `EXILED/Plugins` folder.
4. Restart the server to generate the default configuration file.

---

## 🎮 Usage

Command: `rainbowlights` (Alias: `rwl`)

- **Turn off & reset lights:**
  `rwl 0`
- **Enable in Sync mode:**
  `rwl 1 0`
- **Enable in Zone mode:**
  `rwl 1 1 <ZoneType>` *(e.g., `rwl 1 1 HeavyContainment`)*

---

## ⚙️ Configuration

Once generated, you can customize the plugin inside your EXILED config file:

```yaml
rainbow_lights:
  # Enables or disables the RainbowLightsSystem plugin.
  is_enabled: true
  # Enables or disables debug mode.
  debug: false
  # Permission required to execute the rainbowlights / rwl command.
  permission: FacilityManagement
  # Delay in seconds between each color step.
  interval: 0.5
