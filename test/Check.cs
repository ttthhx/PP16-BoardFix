using System;
using System.IO;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Linq;
using HarmonyLib;
using PP16BoardFix;
using UnityEngine;
class Check {
    static string[] roots;
    static int Main(string[] args) {
        roots = args;
        AppDomain.CurrentDomain.AssemblyResolve += (s,a) => {
            foreach (var root in roots) {
                var file = Path.Combine(root, new AssemblyName(a.Name).Name+".dll");
                if (File.Exists(file)) return Assembly.LoadFrom(file);
            }
            return null;
        };
        try { return Test(); } catch (Exception ex) { while (ex != null) { System.Console.WriteLine(ex.GetType().FullName + " " + ex.Message); ex=ex.InnerException; } return 1; }
    }
    // Stop after rank bookkeeping. Health, coins and trophies need a live Unity scene.
    public static IEnumerable<CodeInstruction> RankOnly(IEnumerable<CodeInstruction> instructions) {
        foreach (var c in instructions) {
            yield return c;
            if (c.opcode == OpCodes.Stfld && ((FieldInfo)c.operand).Name == "lastPosition") {
                yield return new CodeInstruction(OpCodes.Ret);
                yield break;
            }
        }
        throw new Exception("No rank assignment");
    }
    static int Test() {
        var target = AccessTools.Method(typeof(UIPlayerScore), "UpdateStats", new Type[] {typeof(int)});
        var init = AccessTools.Method(typeof(BoardPlayer), "Initialize", new Type[] {typeof(GamePlayer)});
        if (init == null || target == null) throw new Exception("Missing game method");
        var il = PatchProcessor.GetOriginalInstructions(target);
        var patched = ScoreFix.GuardIcons(il).ToList();
        int guards = patched.Count(c => c.opcode == OpCodes.Call && ((MethodInfo)c.operand).Name=="Toggle");
        if (guards != 2 || patched.Any(c => c.opcode == OpCodes.Ldelem_Ref)) throw new Exception("Wrong patch sites");
        System.Console.WriteLine("OK: matched both icon accesses on installed game.");
        var h = new Harmony("local.pp16.test");
        h.Patch(target, transpiler: new HarmonyMethod(typeof(ScoreFix), "GuardIcons"));
        h.Patch(init, postfix: new HarmonyMethod(typeof(ScoreFix), "BoardReady"));
        System.Console.WriteLine("OK: both Harmony patches registered in test process.");
        h.Patch(target, transpiler: new HarmonyMethod(typeof(Check), "RankOnly") {priority = Priority.Last});
        var icons = new GameObject[8];
        var player = (BoardPlayer)FormatterServices.GetUninitializedObject(typeof(BoardPlayer));
        var ui = (UIPlayerScore)FormatterServices.GetUninitializedObject(typeof(UIPlayerScore));
        AccessTools.Field(typeof(UIPlayerScore), "m_placements").SetValue(ui, icons);
        AccessTools.Field(typeof(UIPlayerScore), "player").SetValue(ui, player);
        var last = AccessTools.Field(typeof(UIPlayerScore), "lastPosition");
        for (int old = 0; old < 16; old++)
            for (int next = 0; next < 16; next++) {
                player.CurScorePosition = old;
                target.Invoke(ui, new object[] {next});
                if (player.CurScorePosition != next || (int)last.GetValue(ui) != next)
                    throw new Exception("Rank update failed");
            }
        System.Console.WriteLine("OK: 256 transitions, including both rank assignments (empty icons, no rendering).");
        return 0;
    }
}
