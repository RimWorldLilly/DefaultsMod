using Defaults.Defs;
using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;

namespace Defaults.Policies.ReadingPolicies
{
    // This safety patch is deliberately separate from the optional Policies category:
    // vanilla reading-policy generation must remain null-safe even when that category is disabled.
    [HarmonyPatchCategory("ReadingPolicyDatabaseSafety")]
    [HarmonyPatch(typeof(ReadingPolicyDatabase))]
    [HarmonyPatch("GenerateStartingPolicies")]
    public static class Patch_ReadingPolicyDatabase
    {
        public static bool Prefix(ReadingPolicyDatabase __instance)
        {
            if (VanillaPolicyStore.IsGeneratingVanillaPolicies
                || !DefaultsModInitializer.SettingsInitialized
                || !DefaultSettingsCategoryDefOf.Policies.Enabled)
            {
                VanillaPolicyStore.GenerateSafeStartingPolicies(__instance);
                return false;
            }

            List<ReadingPolicy> policies = Settings.Get<List<ReadingPolicy>>(Settings.POLICIES_READING);
            if (policies.NullOrEmpty())
            {
                VanillaPolicyStore.GenerateSafeStartingPolicies(__instance);
                return false;
            }

            foreach (ReadingPolicy policy in policies)
            {
                if (policy == null)
                {
                    continue;
                }

                ReadingPolicy readingPolicy = __instance.MakeNewReadingPolicy();
                readingPolicy.label = policy.label;
                readingPolicy.CopyFrom(policy);
            }

            return false;
        }
    }
}
