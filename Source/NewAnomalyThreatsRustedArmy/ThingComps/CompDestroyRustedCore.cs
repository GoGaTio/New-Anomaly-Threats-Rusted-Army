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
using static System.Net.Mime.MediaTypeNames;

namespace NAT
{
    public class CompProperties_DestroyRustedCore : CompProperties_Interactable
    {
        public CompProperties_DestroyRustedCore()
        {
            compClass = typeof(CompDestroyRustedCore);
            activeTicks = 1;
            ticksToActivate = 180;
            activateTexPath = "UI/Commands/DestroyUnnaturalCorpse";
            targetingParameters = new TargetingParameters
            {
                canTargetBuildings = false,
                canTargetAnimals = false,
                canTargetMechs = false,
                onlyTargetControlledPawns = true
            };
        }
    }
    public class CompDestroyRustedCore : CompInteractable
    {
        public RustedCore Core => (RustedCore)parent;

        public new CompProperties_DestroyRustedCore Props => (CompProperties_DestroyRustedCore)props;

        public override void OrderForceTarget(LocalTargetInfo target)
        {
            if (Core.Rust.Faction == Faction.OfPlayer)
            {
                Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("NAT_DestroyCoreConfirmation".Translate(Core.Rust.Name.ToStringFull), delegate
                {
                    OrderActivation(target.Pawn);
                }));
            }
            else
            {
                OrderActivation(target.Pawn);
            }
        }

        protected override void OnInteracted(Pawn caster)
        {
            Core.Destroy();
        }

        public override string CompInspectStringExtra()
        {
            return null;
        }

        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
        {
            AcceptanceReport acceptanceReport = CanInteract(selPawn);
            FloatMenuOption floatMenuOption = new FloatMenuOption(Props.jobString.CapitalizeFirst(), delegate
            {
                if (Core.Rust.Faction == Faction.OfPlayer)
                {
                    Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("NAT_DestroyCoreConfirmation".Translate(Core.Rust.Name.ToStringFull, Core.Rust.kindDef.label), delegate
                    {
                        OrderActivation(selPawn);
                    }));
                }
                else
                {
                    OrderActivation(selPawn);
                }
            });
            if (!acceptanceReport.Accepted)
            {
                floatMenuOption.Disabled = true;
                floatMenuOption.Label = floatMenuOption.Label + " (" + acceptanceReport.Reason + ")";
            }
            yield return floatMenuOption;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo item in base.CompGetGizmosExtra())
            {
                if (item is Command_Action command_Action)
                {
                    command_Action.defaultLabel = "NAT_RustedCoreDeactivate".Translate(parent.Label);
                    command_Action.defaultDesc = "NAT_RustedCoreDeactivateDesc".Translate(parent.Label);
                }
                yield return item;
            }
        }

        private void OrderActivation(Pawn pawn)
        {
            Job job = JobMaker.MakeJob(JobDefOf.InteractThing, parent);
            job.count = 1;
            job.playerForced = true;
            pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc);
        }
    }
}