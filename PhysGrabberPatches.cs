using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace UnlimitedRange;

[HarmonyPatch(typeof(PhysGrabber))]
internal static class PhysGrabberPatches
{
    [HarmonyPatch("Update")]
    [HarmonyPostfix]
    private static void ClampGrabRange(PhysGrabber __instance)
    {
        var max = UnlimitedRange.GetMaxGrabRange();
        __instance.grabRange = Mathf.Clamp(__instance.grabRange, 0f, max);

        // Keep held-object pull distance based on CURRENT grab range (includes upgrades),
        // then scaled by configured percent.
        var holdDistance = __instance.grabRange * UnlimitedRange.GetExtendedItemRangePercent();
        __instance.maxDistanceFromPlayer = Mathf.Clamp(holdDistance, __instance.minDistanceFromPlayer, __instance.grabRange);
    }

    [HarmonyPatch("RayCheck")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> RayCheck_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var list = new List<CodeInstruction>(instructions);
        var replaced = false;

        for (var i = 0; i < list.Count; i++)
        {
            var instruction = list[i];
            if (!replaced && instruction.opcode == OpCodes.Ldc_R4 && instruction.operand is float value && Mathf.Approximately(value, 10f))
            {
                var replacement = new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(UnlimitedRange), nameof(UnlimitedRange.GetRaycastMaxDistance)))
                {
                    labels = instruction.labels,
                    blocks = instruction.blocks
                };
                list[i] = replacement;
                replaced = true;
            }
        }

        if (!replaced)
        {
            UnlimitedRange.Logger.LogWarning("Could not patch PhysGrabber.RayCheck maxDistance constant.");
        }

        return list;
    }
}
