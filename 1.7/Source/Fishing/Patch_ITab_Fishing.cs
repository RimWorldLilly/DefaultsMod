using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Defaults.Fishing
{
    [HarmonyPatchCategory("Fishing")]
    [HarmonyPatch(typeof(ITab_Fishing), "FillTab")]
    [HarmonyPatchMod("Ludeon.RimWorld.Odyssey")]
    public static class Patch_ITab_Fishing
    {
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            List<CodeInstruction> code = instructions.ToList();
            List<int> minimumPopulationConstants = new List<int>();

            for (int i = 0; i < code.Count; i++)
            {
                if (code[i].opcode != OpCodes.Ldc_R4
                    || !(code[i].operand is float value)
                    || value != 10f)
                {
                    continue;
                }

                // The vanilla minimum is calculated as 10f / (float)waterBody.MaxPopulation.
                // Only replace the 10f constant that participates in a division; leave UI spacing intact.
                int searchEnd = Math.Min(code.Count, i + 5);
                for (int j = i + 1; j < searchEnd; j++)
                {
                    if (code[j].opcode == OpCodes.Div)
                    {
                        minimumPopulationConstants.Add(i);
                        break;
                    }

                    if (code[j].opcode == OpCodes.Call
                        || code[j].opcode == OpCodes.Callvirt
                        || code[j].opcode.FlowControl == FlowControl.Branch
                        || code[j].opcode.FlowControl == FlowControl.Return)
                    {
                        break;
                    }
                }
            }

            if (minimumPopulationConstants.Count != 1)
            {
                Verse.Log.Warning($"[Defaults] Could not safely identify the vanilla fishing population minimum in ITab_Fishing.FillTab (matches: {minimumPopulationConstants.Count}). Keeping the original UI slider limit.");
                return code;
            }

            code[minimumPopulationConstants[0]].operand = 0f;
            return code;
        }
    }
}
