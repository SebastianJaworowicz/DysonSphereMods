# FactoryOverclock

Global throughput and speed multiplier for your entire factory. Scales production speeds for Assemblers, Smelters, Miners, Labs, and even Silos/Ejectors while dynamically scaling power requirements to balanced levels.

---

## Technical Information

### Mechanics and Configuration
- `Hotkey`: `KeypadMinus` to toggle overclocking.
- Independent multipliers for machine types (Assemblers, Belts, Sorters, Silos, etc.).
- Advanced Mining Machines retain their individual 100–300% slider setting across saves. `miningMultiplier` multiplies the selected speed (e.g. 300% × 2 = 600% effective speed), including in the mining rate display. The slider remains unchanged. Power demand retains the vanilla slider curve, with the mod's multiplier and `drawMultipler` applied to base work energy.
- Upgrading or downgrading a production building immediately reapplies its overclock and power demand, including active proliferator speed and bonus-product rates.

### Deep Technical Details
Uses Harmony transpilers to double-tick logistics (splitters/pilers) and pre-calculates component work-energy logic to ensure high performance even at 20x speed.

### Dependencies
* **BepInEx, CommonAPI**

---
**Game Version:** V0.10.34.28485
**Developer:** Valoneu
