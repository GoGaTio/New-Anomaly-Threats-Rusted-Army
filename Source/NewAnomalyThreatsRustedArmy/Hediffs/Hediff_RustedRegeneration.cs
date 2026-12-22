using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace NAT
{
    public class Hediff_RustedRegeneration : Hediff
    {
        private HediffStage curStage;

        public override HediffStage CurStage
        {
            get
            {
                if (curStage == null)
                {
                    curStage = new HediffStage();
                    curStage.naturalHealingFactor = 2.5f;
                    curStage.regeneration = Severity;
                }
                return curStage;
            }
        }

        public override float Severity { get => base.Severity; set { base.Severity = value; curStage = null; } }

        public override bool Visible => false;
    }
}
