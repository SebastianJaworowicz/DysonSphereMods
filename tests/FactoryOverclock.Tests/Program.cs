using System;
using FactoryOverclock;

static void Check(string name, int speed, int speedOverride, int extraSpeed, bool replicating, int targetSpeed, int expectedOverride, int expectedExtra)
{
    ProductionSpeed.Apply(ref speed, ref speedOverride, ref extraSpeed, replicating, targetSpeed);
    if (speed != targetSpeed || speedOverride != expectedOverride || extraSpeed != expectedExtra)
        throw new Exception($"{name}: got ({speed}, {speedOverride}, {extraSpeed}), expected ({targetSpeed}, {expectedOverride}, {expectedExtra})");
    // A second refresh (e.g. save reload, toggle or repeated synchronization) must not multiply again.
    ProductionSpeed.Apply(ref speed, ref speedOverride, ref extraSpeed, replicating, targetSpeed);
    if (speed != targetSpeed || speedOverride != expectedOverride || extraSpeed != expectedExtra)
        throw new Exception($"{name}: second refresh changed the effective speeds");
    Console.WriteLine($"PASS: {name}");
}

Check("Active upgraded machine, 150% base with 2x overclock", 15000, 15000, 0, true, 30000, 30000, 0);
Check("Active speed-up proliferator", 15000, 18750, 0, true, 30000, 37500, 0);
Check("Active extra-products proliferator", 15000, 15000, 37500, true, 30000, 30000, 75000);
Check("Active lab or assembler downgrade", 30000, 37500, 0, true, 20000, 25000, 0);
Check("Turn overclock off during an active bonus cycle", 30000, 30000, 75000, true, 15000, 15000, 37500);
Check("Idle upgraded machine", 15000, 15000, 37500, false, 30000, 30000, 0);
Check("New machine without active recipe", 10000, 10000, 0, false, 20000, 20000, 0);
Check("Uninitialized active speed", 0, 0, 0, true, 15000, 15000, 0);
Console.WriteLine("All production speed regression tests passed.");
