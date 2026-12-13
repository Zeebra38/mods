using HarmonyLib;

namespace CanEmAllInfiniteAmmo;

internal static class AmmoPatches
{
    private static void RefreshPlayerBulletDisplay(int amount)
    {
        BulletCounter.Instance?.UpdateBulletCount(amount);
    }

    private static void Refill(Pistol weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.bulletCount = weapon.maxBulletCount;
        RefreshPlayerBulletDisplay(weapon.maxBulletCount);
    }

    private static void Refill(AK47 weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.bulletCount = weapon.maxBulletCount;
        RefreshPlayerBulletDisplay(weapon.maxBulletCount);
    }

    private static void Refill(SMG weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.bulletCount = weapon.maxBulletCount;
        RefreshPlayerBulletDisplay(weapon.maxBulletCount);
    }

    private static void Refill(Chainsaw weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.fuel = weapon.maxFuel;
        BulletCounter.Instance?.UpdateFuelCount(weapon.maxFuel);
    }

    private static void Refill(Shotgun weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.bulletCount = weapon.maxBulletCount;
        RefreshPlayerBulletDisplay(weapon.maxBulletCount);
    }

    private static void Refill(RocketLauncher weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.bulletCount = weapon.maxBulletCount;
        RefreshPlayerBulletDisplay(weapon.maxBulletCount);
    }

    private static void Refill(FlameThrower weapon)
    {
        if (!Plugin.InfinitePlayerAmmo.Value)
            return;

        weapon.fuel = weapon.maxFuel;
        BulletCounter.Instance?.UpdateFuelCount(weapon.maxFuel);
    }

    [HarmonyPatch(typeof(Pistol), nameof(Pistol.Update))]
    private static class PistolPatch
    {
        private static void Prefix(Pistol __instance) => Refill(__instance);

        private static void Postfix(Pistol __instance)
        {
            Refill(__instance);
        }
    }

    [HarmonyPatch(typeof(AK47), nameof(AK47.Update))]
    private static class AK47Patch
    {
        private static void Prefix(AK47 __instance) => Refill(__instance);

        private static void Postfix(AK47 __instance) => Refill(__instance);
    }

    [HarmonyPatch(typeof(SMG), nameof(SMG.Update))]
    private static class SMGPatch
    {
        private static void Prefix(SMG __instance) => Refill(__instance);

        private static void Postfix(SMG __instance) => Refill(__instance);
    }

    [HarmonyPatch(typeof(Chainsaw), nameof(Chainsaw.Update))]
    private static class ChainsawPatch
    {
        private static void Prefix(Chainsaw __instance) => Refill(__instance);

        private static void Postfix(Chainsaw __instance) => Refill(__instance);
    }

    [HarmonyPatch(typeof(Shotgun), nameof(Shotgun.Update))]
    private static class ShotgunPatch
    {
        private static void Prefix(Shotgun __instance) => Refill(__instance);

        private static void Postfix(Shotgun __instance)
        {
            Refill(__instance);
        }
    }

    [HarmonyPatch(typeof(RocketLauncher), nameof(RocketLauncher.Update))]
    private static class RocketLauncherPatch
    {
        private static void Prefix(RocketLauncher __instance) => Refill(__instance);

        private static void Postfix(RocketLauncher __instance)
        {
            Refill(__instance);
        }
    }

    [HarmonyPatch(typeof(FlameThrower), nameof(FlameThrower.Update))]
    private static class FlameThrowerPatch
    {
        private static void Prefix(FlameThrower __instance) => Refill(__instance);

        private static void Postfix(FlameThrower __instance)
        {
            Refill(__instance);
        }
    }

    [HarmonyPatch(typeof(Turret), nameof(Turret.Update))]
    private static class TurretPatch
    {
        private static void Prefix(Turret __instance) => Refill(__instance);

        private static void Postfix(Turret __instance)
        {
            Refill(__instance);
        }

        private static void Refill(Turret turret)
        {
            if (!Plugin.InfiniteTurretAmmo.Value)
                return;

            turret.bulletCount = turret.maxBulletCount;
            turret.UpdateBulletCountText();
        }
    }
}
