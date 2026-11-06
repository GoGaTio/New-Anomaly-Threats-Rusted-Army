using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using RimWorld;
using RimWorld.BaseGen;
using RimWorld.IO;
using RimWorld.Planet;
using RimWorld.QuestGen;
using RimWorld.SketchGen;
using RimWorld.Utility;
using LudeonTK;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Verse.Grammar;
using Verse.Noise;
using Verse.Profile;
using Verse.Sound;
using Verse.Steam;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace NAT
{
	/*public class IncidentWorker_RustedMechanismArrival : IncidentWorker, IAnomalyEvent
	{
		public Def Def => def;

		public float CommonalityFactor { get; set; } = 1f;

		public bool AdjustPoints => false;

		public float PointsFactor { get; set; } = 1f;

		public override float BaseChanceThisGame => base.BaseChanceThisGame * CommonalityFactor;

		protected override bool CanFireNowSub(IncidentParms parms)
		{
			Map map = (Map)parms.target;
			IntVec3 cell;
			return TryFindCell(out cell, map);
		}

		protected override bool TryExecuteWorker(IncidentParms parms)
		{
			Map map = (Map)parms.target;
			return true;
		}

		private static bool TryFindCell(out IntVec3 cell, Map map)
		{
			return CellFinderLoose.TryFindSkyfallerCell(NATRADefOf.NAT_RustedChunk1x1Incoming, map, TerrainAffordanceDefOf.Light, out cell, 10, default(IntVec3), -1, allowRoofedCells: true, allowCellsWithItems: false, allowCellsWithBuildings: false, colonyReachable: false, avoidColonistsIfExplosive: true, alwaysAvoidColonists: true, delegate (IntVec3 x)
			{
				if ((float)x.DistanceToEdge(map) < 20f + (float)map.Size.x * 0.1f)
				{
					return false;
				}
				foreach (IntVec3 item in CellRect.CenteredOn(x, 1, 1))
				{
					if (!item.InBounds(map) || !item.Standable(map) || item.Fogged(map))
					{
						return false;
					}
				}
				return true;
			});
		}
	}*/
}