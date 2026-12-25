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
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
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
using RimWorld.SketchGen;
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

namespace NAT
{
    public class ThingSetMaker_RustedCore : ThingSetMaker
    {
        public List<PawnGenOption> options = new List<PawnGenOption>();

        public bool clearInventory = true;

        public IntRange countRange = IntRange.One;

		public bool singleKindForWholeBatch = true;

        protected override void Generate(ThingSetMakerParams parms, List<Thing> outThings)
        {
			PawnKindDef kind = singleKindForWholeBatch ? options.RandomElementByWeight(x => x.selectionWeight).kind : null;
            int count = countRange.RandomInRange;
            for (int i = 0; i < count; i++)
            {
				if (!singleKindForWholeBatch)
				{
                    kind = options.RandomElementByWeight(x => x.selectionWeight).kind;
                }
				RustedPawn rust = (RustedPawn)PawnGenerator.GeneratePawn(kind, Faction.OfEntities);
                if (clearInventory)
                {
                    rust.apparel.DestroyAll();
                    rust.equipment.DestroyAllEquipment();
                    rust.inventory.DestroyAll();
                }
                outThings.Add(rust.MakeCore());
            }
        }

        protected override IEnumerable<ThingDef> AllGeneratableThingsDebugSub(ThingSetMakerParams parms)
        {
            yield return NATRADefOf.NAT_RustedCore;
        }
    }

    public class ThingSetMaker_FridgePawn : ThingSetMaker
	{
		public PawnKindDef killerKind;

		public bool allowApparel = false;

		public IntRange countRange;

		public FloatRange? corpseAgeRangeDays;

		private Pawn killer;

		public Pawn RandomPawn()
        {
			Find.FactionManager.AllFactionsVisible.TryRandomElement((Faction f) => f.def.humanlikeFaction && !f.Hidden && !f.temporary && !f.IsPlayer && !f.defeated && ((f.def.basicMemberKind != null) || (f.def.pawnGroupMakers.Any((PawnGroupMaker x) => x.options.Any((PawnGenOption y) => y.kind.race.race.meatDef == ThingDefOf.Meat_Human)))), out var faction);
			return PawnGenerator.GeneratePawn(PawnKindFromFaction(faction), faction);
		}

		public PawnKindDef PawnKindFromFaction(Faction f)
        {
			PawnKindDef kind = null;
			int i = 0;
			while(i < 50)
            {
				kind = f.RandomPawnKind();
				if(kind.race.race.meatDef == ThingDefOf.Meat_Human)
                {
					return kind;
                }
				i++;
            }
			return f.def.basicMemberKind ?? PawnKindDefOf.Villager;
		}

		private Pawn CorpsePawn(ThingSetMakerParams parms)
        {
			Faction faction = parms.makingFaction;
			if (faction == null)
            {
				return RandomPawn();
			}
			return PawnGenerator.GeneratePawn(PawnKindFromFaction(GenStep_RustedBase.defeatedFaction ?? parms.makingFaction), GenStep_RustedBase.defeatedFaction ?? parms.makingFaction);
		}
		protected override void Generate(ThingSetMakerParams parms, List<Thing> outThings)
		{
			killer = PawnGenerator.GeneratePawn(killerKind, Faction.OfEntities);
			int count = countRange.RandomInRange;
			for (int i = 0; i < count; i++)
            {
				Pawn pawn = CorpsePawn(parms);
                if (!allowApparel)
                {
					pawn.apparel.DestroyAll();
					pawn.equipment.DestroyAllEquipment();
					pawn.inventory.DestroyAll();
                }
				HealthUtility.SimulateKilledByPawn(pawn, killer);
				Corpse corpse = pawn.Corpse;
				if (corpse == null)
				{
					continue;
				}
				if (corpseAgeRangeDays.HasValue)
				{
					int num = Mathf.RoundToInt(corpseAgeRangeDays.Value.RandomInRange * 60000f);
					pawn.Corpse.timeOfDeath = Find.TickManager.TicksGame - num;
				}
				outThings.Add(corpse);
			}
		}

		protected override IEnumerable<ThingDef> AllGeneratableThingsDebugSub(ThingSetMakerParams parms)
		{
			yield return ThingDefOf.Human.race.corpseDef;
		}

		public override IEnumerable<string> ConfigErrors()
		{
			if (killerKind == null)
			{
				yield return "killerKind is null.";
			}
		}
	}
}
