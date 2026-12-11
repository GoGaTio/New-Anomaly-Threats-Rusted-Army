using RimWorld;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace NAT
{
    public class LordToil_WaitRustRecruit : LordToil, ITalkToTarget
    {
        public IntVec3 waitSpot;

        public Pawn target;

        private ChoiceLetter_AcceptRust letter;

        private const float WanderRadius = 10f;

        public LordToil_WaitRustRecruit(Pawn target, IntVec3 waitSpot)
        {
            this.waitSpot = waitSpot;
            this.target = target;
        }

        public override void UpdateAllDuties()
        {
            for (int i = 0; i < lord.ownedPawns.Count; i++)
            {
                lord.ownedPawns[i].mindState.duty = new PawnDuty(DutyDefOf.WanderClose_NoNeeds, waitSpot, WanderRadius);
            }
            ((RustedPawn)target).Comp.hasQuestionMark = true;
        }

        public override void DrawPawnGUIOverlay(Pawn pawn)
        {
            if (pawn == target)
            {
                pawn.Map.overlayDrawer.DrawOverlay(pawn, OverlayTypes.QuestionMark);
            }
        }

        public void Notify_PawnTalkedTo(Pawn pawn)
        {
            if (letter != null)
            {
                letter.OpenLetter();
                return;
            }
            TaggedString label = lord.ownedPawns.Count > 1 ? "NAT_LetterRustsGroupJoins".Translate(target.Named("RUST")) : "NAT_LetterSingleRustJoins".Translate(target.Named("RUST"));
            TaggedString text = (lord.ownedPawns.Count > 1 ? "NAT_LetterRustsGroupJoins_Desc".Translate(target.Named("RUST"), lord.ownedPawns.Count.Named("COUNT")) : "NAT_LetterSingleRustJoins_Desc".Translate(target.Named("RUST"))).CapitalizeFirst();
            letter = (ChoiceLetter_AcceptRust)LetterMaker.MakeLetter(label, text, NATRADefOf.NAT_AcceptRust);
            letter.rustLord = lord;
            letter.speaker = pawn;
            Find.LetterStack.ReceiveLetter(letter);
            letter.OpenLetter();
        }

        public override void Cleanup()
        {
            base.Cleanup();
            ((RustedPawn)target).Comp.hasQuestionMark = false;
        }

        public override IEnumerable<FloatMenuOption> ExtraFloatMenuOptions(Pawn requester, Pawn current)
        {
            if (target != requester)
            {
                yield break;
            }
            yield return (!current.CanReach(requester, PathEndMode.OnCell, Danger.Deadly)) ? new FloatMenuOption("CannotTalkTo".Translate(requester) + ": " + "NoPath".Translate().CapitalizeFirst(), null) : (current.health.capacities.CapableOf(PawnCapacityDefOf.Talking) ? FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption("TalkTo".Translate(requester), delegate
            {
                Job job = JobMaker.MakeJob(NATDefOf.NAT_TalkTo, requester);
                job.playerForced = true;
                current.jobs.TryTakeOrderedJob(job, JobTag.Misc);
            }), current, requester) : new FloatMenuOption("CannotTalkTo".Translate(requester) + ": " + "Incapable".Translate().CapitalizeFirst(), null));
        }
    }

    public class ChoiceLetter_AcceptRust : ChoiceLetter
    {
        public Lord rustLord;

        public Pawn speaker;

        public override bool CanDismissWithRightClick => false;

        public override bool CanShowInLetterStack => true;

        public override IEnumerable<DiaOption> Choices
        {
            get
            {
                if (base.ArchivedOnly || rustLord == null || !rustLord.AnyActivePawn)
                {
                    yield return base.Option_Close;
                    yield break;
                }
                DiaOption diaOption = new DiaOption("AcceptButton".Translate());
                DiaOption optionReject = new DiaOption("RejectLetter".Translate());
                diaOption.action = delegate
                {
                    foreach(Pawn p in rustLord.ownedPawns.ToList())
                    {
                        p.SetFaction(speaker.Faction);
                    }
                    Find.LetterStack.RemoveLetter(this);
                };
                diaOption.resolveTree = true;
                optionReject.action = delegate
                {
                    rustLord.GotoToil(rustLord.Graph.lordToils.Last());
                    Find.LetterStack.RemoveLetter(this);
                };
                optionReject.resolveTree = true;
                yield return diaOption;
                yield return optionReject;
                if (lookTargets.IsValid())
                {
                    yield return base.Option_JumpToLocationAndPostpone;
                }
                yield return base.Option_Postpone;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref rustLord, "rustLord");
            Scribe_References.Look(ref speaker, "speaker");
        }
    }
}
