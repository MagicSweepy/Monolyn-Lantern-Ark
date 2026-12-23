using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace MonolynLanternArk;

public class ScenPart_LanternArkArrival : ScenPart_PlayerPawnsArriveMethod
{
    public override void GenerateIntoMap(Map map)
    {
        if (Find.GameInitData == null)
        {
            return;
        }

        List<Thing> startingItems = new List<Thing>();
        foreach (ScenPart part in Find.Scenario.AllParts)
        {
            startingItems.AddRange(part.PlayerStartingThings());
        }

        foreach (Pawn pawn in Find.GameInitData.startingAndOptionalPawns)
        {
            foreach (ThingDefCount item in Find.GameInitData.startingPossessions[pawn])
            {
                startingItems.Add(StartingPawnUtility.GenerateStartingPossession(item));
            }
        }

        DoGravship(map, startingItems);
    }

    private static void DoGravship(Map map, List<Thing> startingItems)
    {
        Sketch sketch = LanternArkShipBuilder.Build();
        sketch.RecacheAll();
        HashSet<IntVec3> occupied = sketch.OccupiedRect.Cells
            .Select(c => c - sketch.OccupiedCenter)
            .ToHashSet();
        List<CellRect> usedRects = MapGenerator.GetOrGenerateVar<List<CellRect>>("UsedRects");

        map.regionAndRoomUpdater.Enabled = true;
        IntVec3 playerStartSpot = MapGenerator.PlayerStartSpot;
        if (!MapGenerator.PlayerStartSpotValid)
        {
            GenStep_ReserveGravshipArea.SetStartSpot(map, occupied, usedRects);
            playerStartSpot = MapGenerator.PlayerStartSpot;
        }

        GravshipPlacementUtility.ClearAreaForGravship(map, playerStartSpot, occupied);
        List<Thing> spawnedThings = new List<Thing>();
        sketch.Spawn(
            map,
            playerStartSpot,
            Faction.OfPlayer,
            Sketch.SpawnPosType.OccupiedCenter,
            Sketch.SpawnMode.Normal,
            wipeIfCollides: true,
            forceTerrainAffordance: true,
            clearEdificeWhereFloor: true,
            spawnedThings: spawnedThings,
            dormant: false,
            buildRoofsInstantly: true);

        IntVec3 offset = playerStartSpot - sketch.OccupiedCenter;
        CellRect cellRect = sketch.OccupiedRect.MovedBy(offset);
        usedRects.Add(cellRect);

        foreach (Pawn pawn in Find.GameInitData.startingAndOptionalPawns)
        {
            if (!cellRect.TryRandomElement(
                    cell => cell.Standable(map) && (cell.GetTerrain(map)?.IsSubstructure ?? false),
                    out IntVec3 cell2))
            {
                Log.Error("Could not find a valid spawn location for pawn " + pawn.Name);
            }
            else
            {
                GenPlace.TryPlaceThing(pawn, cell2, map, ThingPlaceMode.Near);
            }
        }

        foreach (Thing startingItem in startingItems)
        {
            if (startingItem.def.CanHaveFaction)
            {
                startingItem.SetFactionDirect(Faction.OfPlayer);
            }

            int remaining = startingItem.stackCount;
            int attempts = 99;
            while (remaining > 0 && attempts-- > 0)
            {
                if (spawnedThings
                        .Where(t => t.def == ThingDefOf.Shelf || t.def == ThingDefOf.ShelfSmall)
                        .TryRandomElement(out Thing shelf))
                {
                    IntVec3 randomCell = shelf.OccupiedRect().RandomCell;
                    Thing thing = startingItem.SplitOff(Math.Min(startingItem.def.stackLimit, remaining));
                    remaining -= thing.stackCount;
                    GenPlace.TryPlaceThing(thing, randomCell, map, ThingPlaceMode.Near);
                }
            }
        }

        foreach (Thing item in spawnedThings)
        {
            if (item.def == ThingDefOf.Door)
            {
                MapGenerator.rootsToUnfog.AddRange(GenAdj.CellsAdjacentCardinal(item));
            }

            if (item.TryGetComp(out CompRefuelable refuelable))
            {
                refuelable.Refuel(refuelable.Props.fuelCapacity);
            }

            if (item is Building_GravEngine engine)
            {
                engine.silentlyActivate = true;
            }
        }

        foreach (IntVec3 cell in cellRect)
        {
            if (cell.GetTerrain(map) == TerrainDefOf.Substructure)
            {
                map.areaManager.Home[cell] = true;
            }
        }
    }
}
