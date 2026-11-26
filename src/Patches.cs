using HarmonyLib;
using UnityEngine;

namespace Cjayride.TamePerf
{
    [HarmonyPatch(typeof(SpawnSystem), nameof(SpawnSystem.GetNrOfInstances),
        new[] { typeof(GameObject), typeof(Vector3), typeof(float), typeof(bool), typeof(bool) })]
    internal static class PatchCensus
    {
        private static bool Prefix(GameObject prefab, Vector3 center, float maxRange, bool eventCreaturesOnly, bool procreationOnly, ref int __result)
        {
            if (!ModConfig.Enabled.Value || !ModConfig.CheapCensus.Value || prefab == null)
            {
                return true;
            }

            if (prefab.GetComponent<BaseAI>() == null)
            {
                return true;
            }

            __result = Census.Count(prefab.name + "(Clone)", center, maxRange, eventCreaturesOnly, procreationOnly);
            return false;
        }
    }

    [HarmonyPatch(typeof(BaseAI), nameof(BaseAI.UpdateAI))]
    internal static class PatchUpdateAI
    {
        private static bool Prefix(BaseAI __instance, ref float dt, ref bool __result)
        {
            if (!IdleGate.TryThrottle(__instance, ref dt))
            {
                return true;
            }

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(BaseAI), "DoIdleSound")]
    internal static class PatchIdleSound
    {
        private static bool Prefix(BaseAI __instance)
        {
            return !IdleGate.ShouldMuteIdleSound(__instance);
        }
    }
}
