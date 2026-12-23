using RimWorld;
using Verse;

namespace MonolynLanternArk;

public static class LanternArkShipBuilder
{
    public static Sketch Build()
    {
        Sketch sketch = new Sketch();

        // One continuous cabin.
        for (int x = 1; x <= 11; x++)
        {
            for (int z = 1; z <= 13; z++)
            {
                sketch.AddTerrain(TerrainDefOf.Substructure, new IntVec3(x, 0, z));
            }
        }

        for (int x = 2; x <= 10; x++)
        {
            for (int z = 14; z <= 17; z++)
            {
                sketch.AddTerrain(TerrainDefOf.Substructure, new IntVec3(x, 0, z));
            }
        }

        // Stern wall.
        for (int x = 0; x <= 12; x++)
        {
            if (x == 4 || x == 8)
            {
                sketch.AddTerrain(TerrainDefOf.Substructure, new IntVec3(x, 0, 0));
                sketch.AddTerrain(TerrainDefOf.Substructure, new IntVec3(x, 0, -1));
                continue;
            }

            AddHull(sketch, x, 0);
        }

        // Body side walls.
        for (int z = 1; z <= 13; z++)
        {
            if (z == 4)
            {
                sketch.AddTerrain(TerrainDefOf.Substructure, new IntVec3(0, 0, z));
                sketch.AddTerrain(TerrainDefOf.Substructure, new IntVec3(12, 0, z));
            }
            else if (z == 10)
            {
                AddDoor(sketch, 0, z);
                AddDoor(sketch, 12, z);
            }
            else
            {
                AddHull(sketch, 0, z);
                AddHull(sketch, 12, z);
            }
        }

        // Bow walls.
        for (int z = 14; z <= 17; z++)
        {
            AddHull(sketch, 1, z);
            AddHull(sketch, 11, z);
        }

        for (int x = 1; x <= 11; x++)
        {
            AddHull(sketch, x, 18);
        }

        sketch.AddThing(ThingDefOf.GravEngine, new IntVec3(6, 0, 3), Rot4.North, spawnOrder: 0.5f);
        sketch.AddThing(ThingDefOf.ChemfuelTank, new IntVec3(1, 0, 2), Rot4.North);
        sketch.AddThing(ThingDefOf.ChemfuelTank, new IntVec3(10, 0, 2), Rot4.North);
        sketch.AddThing(ThingDefOf.SmallThruster, new IntVec3(0, 0, 4), Rot4.East);
        sketch.AddThing(ThingDefOf.SmallThruster, new IntVec3(12, 0, 4), Rot4.West);
        sketch.AddThing(ThingDefOf.SmallThruster, new IntVec3(4, 0, -1), Rot4.North);
        sketch.AddThing(ThingDefOf.SmallThruster, new IntVec3(8, 0, -1), Rot4.North);

        // Midship bridge.
        sketch.AddThing(ThingDefOf.PilotConsole, new IntVec3(6, 0, 7), Rot4.North);

        // Storage shelves.
        AddShelf(sketch, 1, 6);
        AddShelf(sketch, 1, 8);
        AddShelf(sketch, 1, 12);
        AddShelf(sketch, 11, 6);
        AddShelf(sketch, 11, 8);
        AddShelf(sketch, 11, 12);
        sketch.AddThing(ThingDefOf.Shelf, new IntVec3(1, 0, 1), Rot4.North, ThingDefOf.Steel);
        sketch.AddThing(ThingDefOf.Shelf, new IntVec3(10, 0, 1), Rot4.North, ThingDefOf.Steel);

        // Rusted Tower.
        ThingDef tower = DefDatabase<ThingDef>.GetNamedSilentFail("TowerOfLightRust");
        if (tower == null)
        {
            Log.Warning("Could not find ThingDef 'TowerOfLightRust' while building the starting ship.");
            return sketch;
        }

        if (!sketch.AddThing(tower, new IntVec3(6, 0, 15), Rot4.North, wipeIfCollides: false))
        {
            Log.Warning("Could not add the Rusted Tower to the starting ship sketch.");
        }

        return sketch;
    }

    private static void AddShelf(Sketch sketch, int x, int z)
    {
        sketch.AddThing(ThingDefOf.Shelf, new IntVec3(x, 0, z), Rot4.East, ThingDefOf.Steel);
    }

    private static void AddHull(Sketch sketch, int x, int z)
    {
        IntVec3 pos = new IntVec3(x, 0, z);
        sketch.AddTerrain(TerrainDefOf.Substructure, pos);
        sketch.AddThing(ThingDefOf.GravshipHull, pos, Rot4.North, ThingDefOf.Steel);
    }

    private static void AddDoor(Sketch sketch, int x, int z)
    {
        IntVec3 pos = new IntVec3(x, 0, z);
        sketch.AddTerrain(TerrainDefOf.Substructure, pos);
        sketch.AddThing(ThingDefOf.Door, pos, Rot4.North, ThingDefOf.Steel);
    }
}
