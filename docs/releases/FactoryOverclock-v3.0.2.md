## Fixes

- Reapply FactoryOverclock multipliers immediately after upgrading or downgrading installed production buildings, rather than waiting until the save is reloaded.
- Resynchronize work-energy demand after the game replaces an entity's prototype.
- Preserve active proliferator speed-up and extra-product production rates while changing the base speed of assemblers and laboratories.
- Add regression tests for production speed scaling, repeated synchronization and the overclock toggle.

## Installation

Replace the existing FactoryOverclock DLL or install the ZIP as a local mod. Keep your existing configuration; do not install both versions.

Requires BepInEx and CommonAPI. Based on FactoryOverclock by Valoneu.
