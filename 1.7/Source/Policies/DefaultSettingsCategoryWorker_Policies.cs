using Defaults.Compatibility;
using Defaults.Defs;
using Defaults.Workers;
using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Defaults.Policies
{
    public class DefaultSettingsCategoryWorker_Policies : DefaultSettingsCategoryWorker
    {
        private List<ApparelPolicy> defaultApparelPolicies;
        private List<FoodPolicy> defaultFoodPolicies;
        private List<DrugPolicy> defaultDrugPolicies;
        private List<ReadingPolicy> defaultReadingPolicies;
        private HashSet<Policy> unlockedPolicies;

        public DefaultSettingsCategoryWorker_Policies(DefaultSettingsCategoryDef def) : base(def)
        {
        }

        public override void OpenSettings()
        {
            Find.WindowStack.Add(new Dialog_Policies(def));
        }

        protected override bool GetCategorySetting(string key, out object value)
        {
            switch (key)
            {
                case Settings.POLICIES_APPAREL:
                    value = defaultApparelPolicies;
                    return true;
                case Settings.POLICIES_FOOD:
                    value = defaultFoodPolicies;
                    return true;
                case Settings.POLICIES_DRUG:
                    value = defaultDrugPolicies;
                    return true;
                case Settings.POLICIES_READING:
                    value = defaultReadingPolicies;
                    return true;
                case Settings.UNLOCKED_POLICIES:
                    value = unlockedPolicies;
                    return true;
                default:
                    return base.GetCategorySetting(key, out value);
            }
        }

        protected override bool SetCategorySetting(string key, object value)
        {
            switch (key)
            {
                case Settings.POLICIES_APPAREL:
                    defaultApparelPolicies = value as List<ApparelPolicy>;
                    return true;
                case Settings.POLICIES_FOOD:
                    defaultFoodPolicies = value as List<FoodPolicy>;
                    return true;
                case Settings.POLICIES_DRUG:
                    defaultDrugPolicies = value as List<DrugPolicy>;
                    return true;
                case Settings.POLICIES_READING:
                    defaultReadingPolicies = value as List<ReadingPolicy>;
                    return true;
                case Settings.UNLOCKED_POLICIES:
                    unlockedPolicies = value as HashSet<Policy>;
                    return true;
                default:
                    return base.SetCategorySetting(key, value);
            }
        }

        public override void HandleNewDefs(IEnumerable<Def> defs)
        {
            // Settings can be incomplete while the game initializes asynchronously.
            // Repair missing policy collections before any foreach calls GetEnumerator.
            EnsurePolicyCollections();

            if (defs == null)
            {
                return;
            }

            List<ThingDef> thingDefs = defs.OfType<ThingDef>().ToList();
            List<SpecialThingFilterDef> specialThingFilterDefs = defs.OfType<SpecialThingFilterDef>().ToList();

            var apparelThingDefs = ThingCategoryDefOf.Apparel?.DescendantThingDefs;
            var bookEffectFilters = ThingCategoryDefOf.BookEffects?.DescendantSpecialThingFilterDefs;
            StatDef nutritionStat = StatDefOf.Nutrition;
            ThingDef hemogenPack = ModsConfig.BiotechActive ? ThingDefOf.HemogenPack : null;

            foreach (ApparelPolicy policy in defaultApparelPolicies)
            {
                if (policy == null || policy.filter == null || !IsPolicyUnlocked(policy))
                {
                    continue;
                }

                foreach (ThingDef thingDef in thingDefs)
                {
                    if (apparelThingDefs != null && apparelThingDefs.Contains(thingDef))
                    {
                        policy.filter.SetAllow(thingDef, true);
                    }
                }

                foreach (SpecialThingFilterDef filterDef in specialThingFilterDefs)
                {
                    if (filterDef != null && !filterDef.allowedByDefault)
                    {
                        policy.filter.SetAllow(filterDef, false);
                    }
                }
            }

            foreach (FoodPolicy policy in defaultFoodPolicies)
            {
                if (policy == null || policy.filter == null || !IsPolicyUnlocked(policy))
                {
                    continue;
                }

                foreach (ThingDef thingDef in thingDefs)
                {
                    if (thingDef == null)
                    {
                        continue;
                    }

                    if (nutritionStat != null && thingDef.GetStatValueAbstract(nutritionStat, null) > 0f)
                    {
                        policy.filter.SetAllow(thingDef, true);
                    }

                    if (hemogenPack != null && thingDef == hemogenPack)
                    {
                        policy.filter.SetAllow(thingDef, false);
                    }
                }

                foreach (SpecialThingFilterDef filterDef in specialThingFilterDefs)
                {
                    if (filterDef != null && !filterDef.allowedByDefault)
                    {
                        policy.filter.SetAllow(filterDef, false);
                    }
                }
            }

            foreach (ReadingPolicy policy in defaultReadingPolicies)
            {
                if (policy == null || !IsPolicyUnlocked(policy))
                {
                    continue;
                }

                if (policy.defFilter != null)
                {
                    foreach (ThingDef thingDef in thingDefs)
                    {
                        if (thingDef != null && thingDef.HasComp<CompBook>())
                        {
                            policy.defFilter.SetAllow(thingDef, true);
                        }
                    }
                }

                if (policy.effectFilter != null && bookEffectFilters != null)
                {
                    foreach (SpecialThingFilterDef filterDef in specialThingFilterDefs)
                    {
                        if (filterDef != null
                            && !filterDef.allowedByDefault
                            && bookEffectFilters.Contains(filterDef))
                        {
                            policy.effectFilter.SetAllow(filterDef, false);
                        }
                    }
                }
            }
        }

        private void EnsurePolicyCollections()
        {
            if (unlockedPolicies == null)
            {
                unlockedPolicies = new HashSet<Policy>();
            }
            else
            {
                unlockedPolicies.RemoveWhere(policy => policy == null);
            }

            if (defaultApparelPolicies.NullOrEmpty())
            {
                ResetApparelPolicies();
            }
            if (defaultFoodPolicies.NullOrEmpty())
            {
                ResetFoodPolicies();
            }
            if (defaultDrugPolicies.NullOrEmpty())
            {
                ResetDrugPolicies();
            }
            if (defaultReadingPolicies.NullOrEmpty())
            {
                ResetReadingPolicies();
            }

            RemoveNullPolicies(defaultApparelPolicies);
            RemoveNullPolicies(defaultFoodPolicies);
            RemoveNullPolicies(defaultDrugPolicies);
            RemoveNullPolicies(defaultReadingPolicies);

            // A collection containing only invalid entries is equivalent to a missing collection.
            if (defaultApparelPolicies.NullOrEmpty())
            {
                ResetApparelPolicies();
            }
            if (defaultFoodPolicies.NullOrEmpty())
            {
                ResetFoodPolicies();
            }
            if (defaultDrugPolicies.NullOrEmpty())
            {
                ResetDrugPolicies();
            }
            if (defaultReadingPolicies.NullOrEmpty())
            {
                ResetReadingPolicies();
            }
        }

        private static void RemoveNullPolicies<T>(List<T> policies) where T : Policy
        {
            policies?.RemoveAll(policy => policy == null);
        }

        private bool IsPolicyUnlocked(Policy policy)
        {
            return policy != null && unlockedPolicies != null && unlockedPolicies.Contains(policy);
        }

        protected override void ResetCategorySettings(bool forced)
        {
            if (forced || unlockedPolicies == null)
            {
                unlockedPolicies = new HashSet<Policy>();
            }
            if (forced || defaultApparelPolicies.NullOrEmpty())
            {
                ResetApparelPolicies();
            }
            if (forced || defaultFoodPolicies.NullOrEmpty())
            {
                ResetFoodPolicies();
            }
            if (forced || defaultDrugPolicies.NullOrEmpty())
            {
                ResetDrugPolicies();
            }
            if (forced || defaultReadingPolicies.NullOrEmpty())
            {
                ResetReadingPolicies();
            }
        }

        public void ResetApparelPolicies()
        {
            unlockedPolicies.RemoveWhere(p => p is ApparelPolicy);
            defaultApparelPolicies = VanillaPolicyStore.VanillaApparelPolicies.ListFullCopy();
            unlockedPolicies.Add(defaultApparelPolicies[0]);
        }

        public void ResetFoodPolicies()
        {
            unlockedPolicies.RemoveWhere(p => p is FoodPolicy);
            defaultFoodPolicies = VanillaPolicyStore.VanillaFoodPolicies.ListFullCopy();
            unlockedPolicies.Add(defaultFoodPolicies[0]);
        }

        public void ResetDrugPolicies()
        {
            defaultDrugPolicies = VanillaPolicyStore.VanillaDrugPolicies.ListFullCopy();
        }

        public void ResetReadingPolicies()
        {
            unlockedPolicies.RemoveWhere(p => p is ReadingPolicy);
            defaultReadingPolicies = VanillaPolicyStore.VanillaReadingPolicies.ListFullCopy();
            unlockedPolicies.Add(defaultReadingPolicies[0]);
        }

        protected override void ExposeCategorySettings()
        {
            Scribe_Collections.Look(ref defaultApparelPolicies, Settings.POLICIES_APPAREL, LookMode.Deep);
            Scribe_Collections.Look(ref defaultFoodPolicies, Settings.POLICIES_FOOD, LookMode.Deep);
            Scribe_Collections.Look(ref defaultDrugPolicies, Settings.POLICIES_DRUG, LookMode.Deep);
            ValidateDrugPolicies();
            Scribe_Collections.Look(ref defaultReadingPolicies, Settings.POLICIES_READING, LookMode.Deep);
            Scribe_Collections.Look(ref unlockedPolicies, Settings.UNLOCKED_POLICIES, LookMode.Reference);
            BackwardCompatibilityUtility.MigrateApparelPolicies(defaultApparelPolicies);
            BackwardCompatibilityUtility.MigrateFoodPolicies(defaultFoodPolicies);
            BackwardCompatibilityUtility.MigrateReadingPolicies();
        }

        // Make sure all drug policy entries are for actual drugs
        private void ValidateDrugPolicies()
        {
            if (Scribe.mode != LoadSaveMode.PostLoadInit || defaultDrugPolicies.NullOrEmpty())
            {
                return;
            }

            List<DrugPolicyEntry> entriesToRemove = new List<DrugPolicyEntry>();
            foreach (DrugPolicy drugPolicy in defaultDrugPolicies)
            {
                if (drugPolicy == null)
                {
                    continue;
                }

                entriesToRemove.Clear();
                for (int i = 0; i < drugPolicy.Count; i++)
                {
                    DrugPolicyEntry entry = drugPolicy[i];
                    if (entry == null || entry.drug == null || !entry.drug.IsDrug)
                    {
                        entriesToRemove.Add(entry);
                    }
                }

                if (entriesToRemove.Count == 0)
                {
                    continue;
                }

                List<DrugPolicyEntry> entries = typeof(DrugPolicy).Field("entriesInt").GetValue(drugPolicy) as List<DrugPolicyEntry>;
                if (entries != null)
                {
                    foreach (DrugPolicyEntry entry in entriesToRemove)
                    {
                        entries.Remove(entry);
                    }
                }
            }
        }
    }
}
