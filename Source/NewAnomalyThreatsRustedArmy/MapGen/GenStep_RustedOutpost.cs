using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using DelaunatorSharp;
using Gilzoide.ManagedJobs;
using Ionic.Crc;
using Ionic.Zlib;
using JetBrains.Annotations;
using KTrie;
using LudeonTK;
using RimWorld;
using RimWorld.BaseGen;
using RimWorld.IO;
using RimWorld.Planet;
using RimWorld.QuestGen;
using RimWorld.Utility;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Verse.Grammar;
using Verse.Noise;
using Verse.Profile;
using Verse.Sound;
using Verse.Steam;
using HarmonyLib;

namespace NAT
{
    public class PrefabOption
    {
        public PrefabDef prefab;

        public float cost;

        public float weight;

        public bool canWipeEdifices = false;

		public int maxCount = int.MaxValue;

		public bool mustBeInRoom = false;

		public bool mustBeReachable = false;

        public virtual bool CanBePlaced(IntVec3 c, Map map)
		{
            if (mustBeInRoom && (c.GetRoom(map) == null || !c.GetRoom(map).ProperRoom))
            {
                return false;
            }
            if (mustBeReachable && !map.generatorDef.isUnderground && !map.reachability.CanReachMapEdge(c, TraverseMode.PassDoors))
            {
                return false;
            }
            return true;
		}
    }

    public class GenStep_RustedOutpost : GenStep
	{
		public SimpleCurve floorChanceFromLayerCurve;

		public List<PrefabOption> prefabs = new List<PrefabOption>();

        public List<PrefabOption> forcedPrefabs = new List<PrefabOption>();

        public FloatRange pointsRange = new FloatRange(1000, 1000);

		public IntRange countRange = new IntRange(int.MaxValue);

		public override int SeedPart => 849686151;

		public bool nearSettlement = true;

        public int rectSize = 45;

        public int expandDistance = 5;

		public override void Generate(Map map, GenStepParams parms)
        {
			float points = parms.sitePart.parms.threatPoints;
			if(!nearSettlement || !MapGenerator.TryGetVar<CellRect>("SettlementRect", out var rect))
			{
				rect = CellRect.FromCell(map.Center).ExpandedBy(rectSize);
			}
			rect = rect.ExpandedBy(expandDistance);
			SpawnMainStructure(rect, map);
            SpawnExteriorPrefabs(rect, map, pointsRange.RandomInRange);
			foreach(IntVec3 cell in rect.Cells)
			{
				if(map.terrainGrid.FoundationAt(cell) != null && map.terrainGrid.BaseTerrainAt(cell) == NATRADefOf.NAT_RustedFloor)
				{
                    map.terrainGrid.RemoveFoundation(cell, false);
                }
			}
		}

		public virtual void SpawnMainStructure(CellRect rect, Map map)
		{

		}

		public void SpawnExteriorPrefabs(CellRect rect, Map map, float points)
		{
			List<IntVec3> cells = rect.Cells.ToList();
			List<PrefabDef> spawnedPrefabs = new List<PrefabDef>();
			IntVec3 cell = IntVec3.Invalid;
			PrefabOption prefab;
			int num = countRange.RandomInRange;
			while (num > 0 && points > 0)
			{
				prefab = prefabs.RandomElementByWeight((PrefabOption x) => x.weight * (x.maxCount > spawnedPrefabs.Count(y => y == x.prefab) ? 1f : 0.00001f));
				if (cells.TryRandomElement(c => prefab.CanBePlaced(c, map) && Validator(c), out cell))
				{
					Rot4 opposite = rect.GetClosestEdge(cell).Opposite;
					points -= prefab.cost;
					PrefabUtility.SpawnPrefab(prefab.prefab, map, cell, opposite, Faction.OfEntities);
					spawnedPrefabs.Add(prefab.prefab);
                    foreach (IntVec3 c in CellRect.FromCell(cell).ExpandedBy(prefab.prefab.size.ToIntVec3.RotatedBy(opposite)))
					{
						if (cells.Contains(c))
						{
							cells.Remove(c);
						}
					}
					if (cells.NullOrEmpty())
					{
						return;
					}
				}
				num--;
				bool Validator(IntVec3 x)
				{
					Rot4 opposite2 = rect.GetClosestEdge(x).Opposite;
					if (x.GetAffordances(map).Contains(TerrainAffordanceDefOf.Light))
					{
						return PrefabUtility.CanSpawnPrefab(prefab.prefab, map, x, opposite2, canWipeEdifices: prefab.canWipeEdifices);
					}
					return false;
				}
			}
		}
    }
}