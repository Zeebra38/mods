using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace CanEmAllInfiniteAmmo;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInProcess("Can 'Em All.exe")]
public sealed class Plugin : BasePlugin
{
    public const string PluginGuid = "zeebra38.canemall.infiniteammo";
    public const string PluginName = "Can 'Em All Infinite Ammo";
    public const string PluginVersion = "0.1.2";

    internal static ConfigEntry<bool> InfinitePlayerAmmo { get; private set; } = null!;
    internal static ConfigEntry<bool> InfiniteTurretAmmo { get; private set; } = null!;

    public override void Load()
    {
        InfinitePlayerAmmo = Config.Bind(
            "Ammo",
            "InfinitePlayerAmmo",
            true,
            "Prevents the player's weapons from consuming ammo.");

        InfiniteTurretAmmo = Config.Bind(
            "Ammo",
            "InfiniteTurretAmmo",
            true,
            "Prevents turrets from consuming ammo.");

        new Harmony(PluginGuid).PatchAll();
        Log.LogInfo($"{PluginName} {PluginVersion} loaded. Vanilla weapon and turret ammo is enabled.");
    }
}
