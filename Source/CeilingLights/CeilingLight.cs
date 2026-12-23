using RimWorld;
using Verse;

namespace CeilingLights
{
    // A light needs a roof over every cell it covers, and goes dark without one.
    public class CompCeilingLight : ThingComp, IThingGlower
    {
        public bool ShouldBeLitNow()
        {
            Map map = parent.Map;
            if (map == null)
            {
                return false;
            }
            foreach (IntVec3 cell in parent.OccupiedRect())
            {
                if (!cell.Roofed(map))
                {
                    return false;
                }
            }
            return true;
        }

        // Roofs send no signal when they are built or removed, so look now and then.
        public override void CompTickRare()
        {
            parent.GetComp<CompGlower>()?.UpdateLit(parent.Map);
        }

        public override string CompInspectStringExtra()
        {
            return ShouldBeLitNow() ? null : (string)"CL_NeedsRoof".Translate();
        }
    }

    public class PlaceWorker_CeilingLight : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
            Thing thingToIgnore = null, Thing thing = null)
        {
            foreach (IntVec3 cell in GenAdj.OccupiedRect(loc, rot, checkingDef.Size))
            {
                Building edifice = cell.GetEdifice(map);
                if (edifice != null && (edifice.def.Fillage == FillCategory.Full || edifice.def.IsDoor))
                {
                    return "CL_NotOnWalls".Translate();
                }
                // A planned roof counts, so lights can be laid out while the room is still being built.
                if (!cell.Roofed(map) && !map.areaManager.BuildRoof[cell])
                {
                    return "CL_NeedsRoof".Translate();
                }
                foreach (Thing other in cell.GetThingList(map))
                {
                    if (other != thingToIgnore && other != thing
                        && GenConstruct.BuiltDefOf(other.def) is ThingDef built && built.HasComp(typeof(CompCeilingLight)))
                    {
                        return "CL_AlreadyLight".Translate();
                    }
                }
            }
            return true;
        }
    }
}
