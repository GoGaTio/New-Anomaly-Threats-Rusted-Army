  using DelaunatorSharp;
using Gilzoide.ManagedJobs;
using HarmonyLib;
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
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

namespace NAT.Rusts
{
    [HarmonyPatch]
    public static class Patch_FindThingToLoad
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(EnterPortalUtility), nameof(EnterPortalUtility.FindThingToLoad));
            yield return AccessTools.Method(typeof(LoadTransportersJobUtility), nameof(LoadTransportersJobUtility.FindThingToLoad));
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> list = instructions.ToList();
            MethodInfo UnloadEverything = AccessTools.Method(typeof(Pawn_InventoryTracker), "get_UnloadEverything");
            int num = list.FindIndex((CodeInstruction ins) => ins.Calls(UnloadEverything));
            Label label = (Label)list[num + 1].operand;
            list.InsertRange(num + 2, new CodeInstruction[3]
            {
                new CodeInstruction(OpCodes.Ldloc_S, (byte)14),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(Patch_FindThingToLoad), nameof(ShouldSkipPawn))),
                new CodeInstruction(OpCodes.Brtrue_S, label)
            });
            return list;
        }

        public static bool ShouldSkipPawn(Pawn pawn)
        {
            if (pawn is RustedPawn rust && !rust.Downed && rust.restNeed?.exhausted != true)
            {
                return true;
            }
            return false;
        }
    }

    [HarmonyPatch]
	public static class Patch_PortalLords
	{
		public static MethodBase TargetMethod()
		{
			return AccessTools.Method(AccessTools.Inner(typeof(EnterPortalUtility), "<>c"), "<MakeLordsAsAppropriate>b__6_0");
		}

		public static bool Prepare(MethodBase method)
		{
			bool flag = AccessTools.Method(AccessTools.Inner(typeof(EnterPortalUtility), "<>c"), "<MakeLordsAsAppropriate>b__6_0") != null;
			//Log.Warning("NATRA - Test1 " + flag);
			return flag;
		}

		[HarmonyPostfix]
		public static void Postfix(Pawn x, ref bool __result)
		{
			if(__result) return;
			if (x is RustedPawn rust)
			{
				if(rust.Downed || !rust.Spawned || rust.restNeed?.exhausted == true)
				{
					__result = false;
				}
				else
				{
					__result = true;
				}
			}
		}
	}

	[HarmonyPatch]
	public static class Patch_TransportersLords
	{
		public static MethodBase TargetMethod()
		{
			return AccessTools.Method(AccessTools.Inner(typeof(TransporterUtility), "<>c"), "<MakeLordsAsAppropriate>b__7_0");
		}

		public static bool Prepare(MethodBase method)
		{
			bool flag = AccessTools.Method(AccessTools.Inner(typeof(TransporterUtility), "<>c"), "<MakeLordsAsAppropriate>b__7_0") != null;
			//Log.Warning("NATRA - Test2 " + flag);
			return flag;
		}

		[HarmonyPostfix]
		public static void Postfix(Pawn x, ref bool __result)
		{
			if (__result) return;
			if (x is RustedPawn rust)
			{
				if (rust.Downed || !rust.Spawned || rust.restNeed?.exhausted == true)
				{
					__result = false;
				}
				else
				{
					__result = true;
				}
			}
		}
	}

    [HarmonyPatch(typeof(TransportersArrivalActionUtility), nameof(TransportersArrivalActionUtility.AnyNonDownedColonist))]
    public static class Patch_TransportersArrivalActionUtility
    {
        [HarmonyPrefix]
        public static void Postfix(IEnumerable<IThingHolder> pods, ref bool __result)
        {
            if (!__result) return;
            foreach (IThingHolder pod in pods)
            {
                ThingOwner directlyHeldThings = pod.GetDirectlyHeldThings();
                for (int i = 0; i < directlyHeldThings.Count; i++)
                {
                    if (directlyHeldThings[i] is RustedPawn rust && rust.EverControllable && !rust.Downed)
                    {
                        __result = true;
                        return;
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(CompShuttle), nameof(CompShuttle.HasPilot), MethodType.Getter)]
    public class Patch_HasPilot
    {

        [HarmonyPostfix]
        public static void Postfix(ref bool __result, CompShuttle __instance)
        {
            if (__result) return;
            ThingOwner innerContainer = __instance.Transporter.innerContainer;
            for (int i = 0; i < innerContainer.Count; i++)
            {
                if (innerContainer[i] is RustedPawn rust && rust.EverControllable && rust.Comp.Props.isHumanlike)
                {
                    __result = true;
                    return;
                }
            }
        }
    }
}