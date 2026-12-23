using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace CeilingLights
{
    // One build menu item for a family of lights: left-click builds the last picked type,
    // right-click lists the types. Built on the game's dropdown so copying a light still works.
    public abstract class Designator_LightGroup : Designator_Dropdown
    {
        private Designator current;

        protected Designator_LightGroup(float order, params string[] defNames)
        {
            Order = order;
            foreach (string defName in defNames)
            {
                Designator_Build build = new Designator_Build(DefDatabase<ThingDef>.GetNamed(defName));
                Add(build);
                if (current == null)
                {
                    current = build;
                }
            }
        }

        protected abstract string GroupKey { get; }

        public override string Label => GroupKey.Translate();

        public override string Desc => (GroupKey + "Desc").Translate() + "\n\n" + current.LabelCap + "\n" + current.Desc;

        public override void ProcessInput(Event ev)
        {
            current.ProcessInput(ev);
        }

        public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions
        {
            get
            {
                foreach (Designator_Build build in Elements.OfType<Designator_Build>().Where(b => b.Visible))
                {
                    ThingDef def = (ThingDef)build.PlacingDef;
                    yield return new FloatMenuOption(def.LabelCap, () =>
                    {
                        current = build;
                        SetActiveDesignator(build);
                        build.ProcessInput(new Event());
                    }, def);
                }
            }
        }
    }

    public class Designator_Spotlights : Designator_LightGroup
    {
        public Designator_Spotlights() : base(2010f, "CL_SpotSingle", "CL_SpotTrack", "CL_SpotCross")
        {
        }

        protected override string GroupKey => "CL_Spotlights";
    }

    public class Designator_Fluorescents : Designator_LightGroup
    {
        public Designator_Fluorescents() : base(2011f, "CL_TubeSingle", "CL_TubeDouble", "CL_TubeQuad")
        {
        }

        protected override string GroupKey => "CL_Fluorescents";
    }
}
