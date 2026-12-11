using LudeonTK;
using RimWorld;
using RimWorld.BaseGen;
using RimWorld.IO;
using RimWorld.Planet;
using RimWorld.QuestGen;
using RimWorld.SketchGen;
using RimWorld.Utility;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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

namespace NAT
{
	public class IncidentWorker_LostRusts : IncidentWorker, IAnomalyEvent
	{
		public Def Def => def;

		public float CommonalityFactor { get; set; } = 1f;

		public bool AdjustPoints => false;

		public float PointsFactor { get; set; } = 1f;

		public override float BaseChanceThisGame => base.BaseChanceThisGame * CommonalityFactor;

		protected override bool TryExecuteWorker(IncidentParms parms)
		{
			Map map = (Map)parms.target;
            IntVec3 center = parms.spawnCenter;
			if(!center.IsValid || center.InBounds(map))
			{
				center = DropCellFinder.FindRaidDropCenterDistant(map);
            }
			IntVec3 dropSpot;
            List<Pawn> rusts = new List<Pawn>();
			for (int i = 0;	i < 3; i++)
			{
				RustedPawn r = (RustedPawn)PawnGenerator.GeneratePawn(NATRADefOf.NAT_RustedSoldier, null);
				if(r.Faction != null)
				{
                    r.SetFaction(null);
                }
				rusts.Add(r);
            }
            foreach (RustedPawn rust in rusts.ToList())
            {
				if(CellFinder.TryFindRandomReachableNearbyCell(center, map, 10f, TraverseParms.For(TraverseMode.PassAllDestroyableThingsNotWater), (IntVec3 c) => DropCellFinder.IsGoodDropSpot(c, map, false, true), null, out dropSpot))
				{
                    Skyfaller_RustedChunk skyfaller = (Skyfaller_RustedChunk)SkyfallerMaker.SpawnSkyfaller(RustedArmyUtility.GetSkyfaller(rust.def), rust, dropSpot, map);
                    skyfaller.faction = null;
                }
				else
				{
                    rusts.Remove(rust);
                }
            }
			if (rusts.NullOrEmpty())
			{
				return false;
			}
            Lord lord = LordMaker.MakeNewLord(null, new LordJob_WaitRustRecruit(center, rusts.First()), map, rusts);
            return true;
        }
	}
}