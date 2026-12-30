using Defaults.Compatibility;
using Defaults.StockpileZones.Shelves;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using Verse;

namespace Defaults.StockpileZones
{
    public class ZoneType : IExposable, IRenameable
    {
        private Type designatorType = typeof(Designator_ZoneAddStockpile_Custom);
        private string name;
        public StoragePriority priority = StoragePriority.Normal;
        public ThingFilter filter = new ThingFilter();
        public StorageSettingsPreset preset;
        public bool locked = true;

        private List<ThingDef> compatibility_allowed;
        private FloatRange compatibility_allowedHitPointsPercents;
        private QualityRange compatibility_allowedQualityLevels;
        private List<SpecialThingFilterDef> compatibility_disallowedSpecialFilters;

        // Scan the complete ZoneType XML node because ThingFilter data can be nested
        // differently by older settings versions and derived storage-zone types.
        internal static void RemoveMissingThingFilterDefs(XmlNode node)
        {
            if (node == null)
            {
                return;
            }

            switch (node.Name)
            {
                case "thingDefs":
                case "disallowedThingDefs":
                    RemoveMissingDefs<ThingDef>(node);
                    break;
                case "categories":
                case "disallowedCategories":
                    RemoveMissingDefs<ThingCategoryDef>(node);
                    break;
                case "specialFiltersToAllow":
                case "specialFiltersToDisallow":
                    RemoveMissingDefs<SpecialThingFilterDef>(node);
                    break;
            }

            for (int i = node.ChildNodes.Count - 1; i >= 0; i--)
            {
                RemoveMissingThingFilterDefs(node.ChildNodes[i]);
            }
        }

        private static void RemoveMissingDefs<TDef>(XmlNode listNode) where TDef : Def, new()
        {
            for (int i = listNode.ChildNodes.Count - 1; i >= 0; i--)
            {
                XmlNode itemNode = listNode.ChildNodes[i];
                if (itemNode.NodeType != XmlNodeType.Element || itemNode.Name != "li")
                {
                    continue;
                }

                string defName = itemNode.InnerText?.Trim();
                if (string.IsNullOrEmpty(defName) || DefDatabase<TDef>.GetNamedSilentFail(defName) == null)
                {
                    listNode.RemoveChild(itemNode);
                }
            }
        }

        public static ZoneType MakeBuiltInStockpileZone()
        {
            ZoneType zoneType = new ZoneType(StorageSettingsPreset.DefaultStockpile.PresetName(), StorageSettingsPreset.DefaultStockpile)
            {
                designatorType = typeof(Designator_ZoneAddStockpile_Resources),
                locked = false
            };
            return zoneType;
        }

        public static ZoneType MakeBuiltInDumpingStockpileZone()
        {
            ZoneType zoneType = new ZoneType(StorageSettingsPreset.DumpingStockpile.PresetName(), StorageSettingsPreset.DumpingStockpile)
            {
                designatorType = typeof(Designator_ZoneAddStockpile_Dumping),
                locked = false
            };
            return zoneType;
        }

        public static ZoneType MakeBuiltInShelfSettings()
        {
            ZoneType zoneType = new ZoneType_Shelf { priority = StoragePriority.Preferred };
            Array.ForEach(new[] { ThingCategoryDefOf.Foods, ThingCategoryDefOf.Manufactured, ThingCategoryDefOf.ResourcesRaw, ThingCategoryDefOf.Items, ThingCategoryDefOf.Weapons, ThingCategoryDefOf.Apparel, ThingCategoryDefOf.BodyParts }, d =>
            {
                zoneType.filter.SetAllow(d, true);
            });
            zoneType.locked = false;
            return zoneType;
        }

        public ZoneType()
        {

        }

        public ZoneType(string name, StorageSettingsPreset preset)
        {
            this.name = name;
            filter.SetFromPreset(preset);
            this.preset = preset;
        }

        public ZoneType(string name, ZoneType other)
        {
            this.name = name;
            priority = other.priority;
            filter.CopyAllowancesFrom(other.filter);
            preset = other.preset;
        }

        public Type DesignatorType => designatorType;

        public virtual string Name => RenamableLabel;

        public string RenamableLabel { get => name; set => name = value; }

        public string BaseLabel => RenamableLabel;

        public string InspectLabel => RenamableLabel;

        public string Desc
        {
            get
            {
                switch (preset)
                {
                    case StorageSettingsPreset.DefaultStockpile: return "DesignatorZoneCreateStorageResourcesDesc".Translate();
                    case StorageSettingsPreset.DumpingStockpile: return "DesignatorZoneCreateStorageDumpingDesc".Translate();
                    case StorageSettingsPreset.CorpseStockpile: return "Defaults_CorpseStockpileZoneDesc".Translate();
                    default: return null;
                }
            }
        }

        public virtual Texture2D Icon
        {
            get
            {
                switch (preset)
                {
                    case StorageSettingsPreset.DefaultStockpile: return Dialog_StockpileZones.DefaultStockpileIcon;
                    case StorageSettingsPreset.DumpingStockpile: return Dialog_StockpileZones.DumpingStockpileIcon;
                    case StorageSettingsPreset.CorpseStockpile: return Dialog_StockpileZones.CorpseStockpileIcon;
                    default: return null;
                }
            }
        }

        public virtual Color IconColor => Color.white;

        public SoundDef Sound
        {
            get
            {
                switch (preset)
                {
                    case StorageSettingsPreset.DefaultStockpile: return SoundDefOf.Designate_ZoneAdd_Stockpile;
                    case StorageSettingsPreset.DumpingStockpile: return SoundDefOf.Designate_ZoneAdd_Dumping;
                    case StorageSettingsPreset.CorpseStockpile: return SoundDefOf.Designate_ZoneAdd_Dumping;
                    default: return null;
                }
            }
        }

        public virtual void ExposeData()
        {
            Scribe_Values.Look(ref designatorType, "designatorType");
            Scribe_Values.Look(ref name, "Name");
            Scribe_Values.Look(ref priority, "Priority");
            Scribe_Values.Look(ref preset, "Preset");
            if (Scribe.mode == LoadSaveMode.LoadingVars && Scribe.loader != null && Scribe.loader.curXmlParent != null)
            {
                RemoveMissingThingFilterDefs(Scribe.loader.curXmlParent);
            }
            Scribe_Deep.Look(ref filter, "filter");
            if (Scribe.mode == LoadSaveMode.LoadingVars && filter == null)
            {
                filter = new ThingFilter();
            }
            Scribe_Values.Look(ref locked, "locked", true);

            ThingFilter compatibilityFilter = BackwardCompatibilityUtility.LoadExposedThingFilter(ref compatibility_allowed, ref compatibility_allowedHitPointsPercents, ref compatibility_allowedQualityLevels, ref compatibility_disallowedSpecialFilters);
            if (compatibilityFilter != null)
            {
                filter = compatibilityFilter;
            }
        }
    }
}
