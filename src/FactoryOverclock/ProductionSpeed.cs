namespace FactoryOverclock
{
    internal static class ProductionSpeed
    {
        // Preserve the active recipe's proliferator-derived ratios while changing the base speed.
        // Both normal and bonus-product progress use these fields directly in the simulation.
        internal static void Apply(ref int speed, ref int speedOverride, ref int extraSpeed, bool replicating, int targetSpeed)
        {
            if (replicating && speed > 0)
            {
                speedOverride = (int)((long)speedOverride * targetSpeed / speed);
                extraSpeed = (int)((long)extraSpeed * targetSpeed / speed);
            }
            else
            {
                speedOverride = targetSpeed;
                extraSpeed = 0;
            }
            speed = targetSpeed;
        }
    }
}
