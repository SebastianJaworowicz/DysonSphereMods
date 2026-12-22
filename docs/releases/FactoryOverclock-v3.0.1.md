## Fixes

- Advanced Mining Machines retain their individual mining speed slider settings when a saved game is loaded.
- The configured mining multiplier now scales the selected speed without overwriting the slider. For example, a 300% slider setting with a 2× multiplier yields 600% effective mining speed.
- The advanced miner panel reflects the effective mining rate, while the slider continues to show its native 100–300% setting.
- Mining follows the overclock toggle; power demand retains the vanilla slider curve with the mod's work-energy scaling.

## Installation

Download `FactoryOverclock-3.0.1.zip` and replace the existing FactoryOverclock plugin in your BepInEx plugins directory, or install the ZIP as a local mod in your mod manager. Keep your existing configuration. Do not install both DLLs.

If a previous version overwrote an advanced miner's slider setting, restore the desired setting once and save the game.

Requires BepInEx and CommonAPI.

Based on the original FactoryOverclock by Valoneu. The fix has been tested in-game by the fork maintainer.
