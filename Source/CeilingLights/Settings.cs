using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace CeilingLights
{
    public class CeilingLightsSettings : ModSettings
    {
        // Light radius as a percentage of each light's normal radius, per light (by defName).
        private Dictionary<string, int> strengths = new Dictionary<string, int>();

        // Version 1.2 had one slider for everything; its value still applies to lights not set since.
        private int shared = 100;

        public int Strength(ThingDef def) => strengths.TryGetValue(def.defName, out int value) ? value : shared;

        public void SetStrength(ThingDef def, int value) => strengths[def.defName] = value;

        public void Reset()
        {
            strengths.Clear();
            shared = 100;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref shared, "strength", 100);
            Scribe_Collections.Look(ref strengths, "strengths", LookMode.Value, LookMode.Value);
            if (strengths == null)
            {
                strengths = new Dictionary<string, int>();
            }
        }
    }

    public class CeilingLightsMod : Mod
    {
        public static CeilingLightsSettings Settings;

        public CeilingLightsMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<CeilingLightsSettings>();
        }

        public override string SettingsCategory() => "Ceiling Lights";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("CL_StrengthDesc".Translate());
            listing.Gap(6f);
            foreach (ThingDef def in LightStrength.Lights)
            {
                int value = Settings.Strength(def);
                listing.Label("CL_Strength".Translate(def.LabelCap, value));
                int picked = Mathf.RoundToInt(listing.Slider(value, 50f, 200f) / 10f) * 10;
                if (picked != value)
                {
                    Settings.SetStrength(def, picked);
                }
            }
            if (listing.ButtonText("CL_Reset".Translate()))
            {
                Settings.Reset();
            }
            listing.End();
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            LightStrength.Apply();
        }
    }

    [StaticConstructorOnStartup]
    public static class LightStrength
    {
        private static readonly Dictionary<ThingDef, float> normalRadius = new Dictionary<ThingDef, float>();

        public static IEnumerable<ThingDef> Lights => normalRadius.Keys.OrderBy(def => def.uiOrder);

        static LightStrength()
        {
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (def.HasComp(typeof(CompCeilingLight)))
                {
                    normalRadius[def] = def.GetCompProperties<CompProperties_Glower>().glowRadius;
                }
            }
            Apply();
        }

        public static void Apply()
        {
            foreach (KeyValuePair<ThingDef, float> light in normalRadius)
            {
                light.Key.GetCompProperties<CompProperties_Glower>().glowRadius =
                    light.Value * CeilingLightsMod.Settings.Strength(light.Key) / 100f;
            }
            if (Current.Game == null)
            {
                return;
            }
            // Lights that are already on keep their old reach until they are registered again.
            foreach (Map map in Find.Maps)
            {
                foreach (ThingDef def in normalRadius.Keys)
                {
                    foreach (Thing thing in map.listerThings.ThingsOfDef(def))
                    {
                        CompGlower glower = thing.TryGetComp<CompGlower>();
                        if (glower != null && glower.Glows)
                        {
                            glower.ForceRegister(map);
                        }
                    }
                }
            }
        }
    }
}
