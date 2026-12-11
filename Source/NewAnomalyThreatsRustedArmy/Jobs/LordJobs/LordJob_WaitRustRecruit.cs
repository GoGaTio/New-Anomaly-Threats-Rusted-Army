using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace NAT
{
    public class LordJob_WaitRustRecruit : LordJob
    {
        private IntVec3 idleSpot;

        private Pawn target;

        public LordJob_WaitRustRecruit()
        {
        }

        public LordJob_WaitRustRecruit(IntVec3 idleSpot, Pawn target)
        {
            this.idleSpot = idleSpot;
            this.target = target;
        }

        public override StateGraph CreateGraph()
        {
            StateGraph stateGraph = new StateGraph();
            LordToil_WaitRustRecruit lordToil_WaitRustRecruit = new LordToil_WaitRustRecruit(target, idleSpot);
            stateGraph.AddToil(lordToil_WaitRustRecruit);
            stateGraph.StartingToil = lordToil_WaitRustRecruit;
            LordToil_ExitMapRust lordToil_ExitMap = new LordToil_ExitMapRust(LocomotionUrgency.Jog, canDig: false, interruptCurrentJob: true);
            lordToil_ExitMap.useAvoidGrid = true;
            stateGraph.AddToil(lordToil_ExitMap);
            Transition transition = new Transition(lordToil_WaitRustRecruit, lordToil_ExitMap);
            transition.AddTrigger(new Trigger_TicksPassed(60000));
            transition.AddTrigger(new Trigger_PawnHarmed(0.33f, requireInstigatorWithFaction: true));
            stateGraph.AddTransition(transition);
            return stateGraph;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref target, "target");
            Scribe_Values.Look(ref idleSpot, "idleSpot");
        }
    }
}
