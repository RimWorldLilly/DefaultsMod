using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Defaults.Policies
{
    [StaticConstructorOnStartup]
    public static class VanillaPolicyStore
    {
        private static readonly OutfitDatabase outfits = new OutfitDatabase();
        private static readonly FoodRestrictionDatabase foodRestrictions = new FoodRestrictionDatabase();
        private static readonly DrugPolicyDatabase drugPolicies = new DrugPolicyDatabase();

        // ReadingPolicyDatabase runs vanilla code that assumes every ThingDef has a thingClass.
        // Defer its construction until the safety patch has been installed.
        private static readonly Lazy<ReadingPolicyDatabase> readingPolicies =
            new Lazy<ReadingPolicyDatabase>(CreateReadingPolicyDatabase);

        public static readonly bool loaded;

        private static bool generatingVanillaPolicies;

        static VanillaPolicyStore()
        {
            loaded = true;
        }

        public static bool IsGeneratingVanillaPolicies => generatingVanillaPolicies;

        private static ReadingPolicyDatabase CreateReadingPolicyDatabase()
        {
            generatingVanillaPolicies = true;
            try
            {
                return new ReadingPolicyDatabase();
            }
            finally
            {
                generatingVanillaPolicies = false;
            }
        }

        public static void GenerateSafeStartingPolicies(ReadingPolicyDatabase database)
        {
            ReadingPolicy all = database.MakeNewReadingPolicy();
            all.label = "AllReadingPolicy".Translate();
            all.defFilter.SetDisallowAll(null, null);

            foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (thingDef.thingClass != null && typeof(Book).IsAssignableFrom(thingDef.thingClass))
                {
                    all.defFilter.SetAllow(thingDef, true);
                }
            }

            AddReadingPolicy(database, "TextbookPolicy", ThingDefOf.TextBook);
            AddReadingPolicy(database, "SchematicPolicy", ThingDefOf.Schematic);
            AddReadingPolicy(database, "NovelPolicy", ThingDefOf.Novel);

            if (ModsConfig.AnomalyActive)
            {
                AddReadingPolicy(database, "TomePolicy", ThingDefOf.Tome);
            }

            if (ModsConfig.OdysseyActive)
            {
                AddReadingPolicy(database, "MapPolicy", ThingDefOf.Map);
            }

            AddReadingPolicy(database, "NoneReadingPolicy", null);
        }

        private static void AddReadingPolicy(ReadingPolicyDatabase database, string labelKey, ThingDef thingDef)
        {
            ReadingPolicy policy = database.MakeNewReadingPolicy();
            policy.label = labelKey.Translate();
            policy.defFilter.SetDisallowAll(null, null);
            if (thingDef != null)
            {
                policy.defFilter.SetAllow(thingDef, true);
            }
        }

        public static ApparelPolicy GetVanillaApparelPolicy(string name) => outfits.AllOutfits.FirstOrDefault(o => o.label.Equals(name));
        public static FoodPolicy GetVanillaFoodPolicy(string name) => foodRestrictions.AllFoodRestrictions.FirstOrDefault(f => f.label.Equals(name));
        public static DrugPolicy GetVanillaDrugPolicy(string name) => drugPolicies.AllPolicies.FirstOrDefault(p => p.label.Equals(name));
        public static ReadingPolicy GetVanillaReadingPolicy(string name) => readingPolicies.Value.AllReadingPolicies.FirstOrDefault(r => r.label.Equals(name));

        public static List<ApparelPolicy> VanillaApparelPolicies => outfits.AllOutfits;
        public static List<FoodPolicy> VanillaFoodPolicies => foodRestrictions.AllFoodRestrictions;
        public static List<DrugPolicy> VanillaDrugPolicies => drugPolicies.AllPolicies;
        public static List<ReadingPolicy> VanillaReadingPolicies => readingPolicies.Value.AllReadingPolicies;
    }
}
