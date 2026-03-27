using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UnlimitedRange;

[BepInPlugin("McHorse.UnlimitedRange", "UnlimitedRange", "1.0")]
public class UnlimitedRange : BaseUnityPlugin
{
    internal static UnlimitedRange Instance { get; private set; } = null!;
    internal new static ManualLogSource Logger => Instance._logger;
    private ManualLogSource _logger => base.Logger;
    internal Harmony? Harmony { get; set; }
    internal static ConfigEntry<int>? MaxGrabRangeConfig { get; private set; }
    internal static ConfigEntry<float>? ExtendedItemRangePercentConfig { get; private set; }

    private void Awake()
    {
        Instance = this;
        
        // Prevent the plugin from being deleted
        this.gameObject.transform.parent = null;
        this.gameObject.hideFlags = HideFlags.HideAndDontSave;

        MaxGrabRangeConfig = Config.Bind(
            "Range",
            "Max Grab Range",
            12,
            new ConfigDescription(
                "Maximum allowed grab range on the player grabber.",
                new AcceptableValueRange<int>( 0, 200)
            )
        );
        ExtendedItemRangePercentConfig = Config.Bind(
            "Range",
            "Extended Range Percent",
            0.83f,
            new ConfigDescription(
                "Held distance as a percentage of current grab range.",
                new AcceptableValueRange<float>(0f, 1f)
            )
        );

        Patch();

        Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} has loaded!");
    }

    internal void Patch()
    {
        Harmony ??= new Harmony(Info.Metadata.GUID);
        Harmony.PatchAll();
    }

    internal void Unpatch()
    {
        Harmony?.UnpatchSelf();
    }

    private void Update()
    {
        // Code that runs every frame goes here
    }

    internal static float GetMaxGrabRange()
    {
        var value = (float)(MaxGrabRangeConfig?.Value ?? 12);
        return Mathf.Max(0f, value);
    }

    internal static float GetExtendedItemRangePercent()
    {
        var value = ExtendedItemRangePercentConfig?.Value ?? 0.8333333f;
        return Mathf.Max(0f, value);
    }

    internal static float GetRaycastMaxDistance()
    {
        return GetMaxGrabRange();
    }
}