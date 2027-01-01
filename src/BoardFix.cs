using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PP16BoardFix
{
    [BepInPlugin("local.pp16.boardfix", "PP16 Board Fix", "1.0.0")]
    [BepInDependency("local.pummelparty16")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            ScoreFix.Log = Logger;
            var h = new Harmony("local.pp16.boardfix");
            h.Patch(AccessTools.Method(typeof(UIPlayerScore), "UpdateStats", new Type[] { typeof(int) }),
                    transpiler: new HarmonyMethod(typeof(ScoreFix), "GuardIcons"));
            Logger.LogInfo("[PP16Fix] scoreboard guard active");
            h.Patch(AccessTools.Method(typeof(BoardPlayer), "Initialize", new Type[] { typeof(GamePlayer) }),
                    postfix: new HarmonyMethod(typeof(ScoreFix), "BoardReady"));
        }
    }

    public static class ScoreFix
    {
        internal static ManualLogSource Log;
        private static bool reported;
        public static void BoardReady(GamePlayer __0)
        {
            if (__0 != null && __0.GlobalID >= 8)
                Log.LogInfo("[PP16Fix] BoardPlayer.Initialize completed GlobalID=" + __0.GlobalID);
        }

        public static void Toggle(GameObject[] icons, int index, bool active)
        {
            if (icons != null && (uint)index < (uint)icons.Length)
            {
                if (!object.ReferenceEquals(icons[index], null)) SetIcon(icons[index], active);
                return;
            }
            if (!reported && Log != null)
            {
                reported = true;
                Log.LogInfo("[PP16Fix] skipped unavailable rank icon, index=" + index
                    + " count=" + (icons == null ? 0 : icons.Length));
            }
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private static void SetIcon(GameObject icon, bool active)
        {
            if (icon != null) icon.SetActive(active);
        }

        // Leave the array and index on the stack for Toggle instead of indexing directly.
        // Preserve the score assignments, UI updates, instruction labels and exception blocks.
        public static IEnumerable<CodeInstruction> GuardIcons(IEnumerable<CodeInstruction> instructions)
        {
            var code = new List<CodeInstruction>(instructions);
            var field = AccessTools.Field(typeof(UIPlayerScore), "m_placements");
            var set = AccessTools.Method(typeof(GameObject), "SetActive", new Type[] { typeof(bool) });
            var toggle = AccessTools.Method(typeof(ScoreFix), "Toggle");
            int edits = 0;
            for (int i = 0; i < code.Count; ++i)
            {
                if (code[i].opcode != OpCodes.Ldfld || !object.Equals(code[i].operand, field)) continue;
                int j = i + 1;
                while (j < code.Count && j <= i + 4 && code[j].opcode != OpCodes.Ldelem_Ref) ++j;
                if (j > i + 4 || j + 2 >= code.Count ||
                    code[j+1].opcode != (edits == 0 ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1) ||
                    !code[j+2].Calls(set))
                    throw new InvalidOperationException("Unexpected UIPlayerScore icon access");
                code[j].opcode = OpCodes.Nop;
                code[j].operand = null;
                code[j+2].opcode = OpCodes.Call;
                code[j+2].operand = toggle;
                ++edits;
            }
            if (edits != 2) throw new InvalidOperationException("Expected two UIPlayerScore icon accesses");
            return code;
        }
    }
}

