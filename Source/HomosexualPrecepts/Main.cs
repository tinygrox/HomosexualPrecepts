using HarmonyLib;
using HomosexualPrecepts.HarmonyPatches;
using RimWorld;
using Verse;

namespace HomosexualPrecepts;

[StaticConstructorOnStartup]
public class Main
{
    private static readonly Harmony s_harmony = new Harmony("tinygrox.rimworldMods.HomosexualPrecepts");

    static Main()
    {
        s_harmony.Patch(
            AccessTools.Method(typeof(IdeoUIUtility), "DoPreceptsInt"),
            prefix: new HarmonyMethod(typeof(IdeoUIUtilityPatches), nameof(IdeoUIUtilityPatches.DoPreceptsIntPrefix))
        );
        s_harmony.Patch(
            AccessTools.Method(typeof(Ideo), nameof(Ideo.RemovePrecept)),
            prefix: new HarmonyMethod(typeof(IdeoPatches), nameof(IdeoPatches.RemovePreceptPrefix))
        );
        // 解决 Pawn.ExitMap 后文化添加的特性被移除的问题
        s_harmony.Patch(
            AccessTools.Method(typeof(Pawn), nameof(Pawn.ExitMap), new[] { typeof(bool), typeof(Rot4) }),
            prefix: new HarmonyMethod(typeof(PawnPatches), nameof(PawnPatches.ExitMapPrefix)),
            finalizer: new HarmonyMethod(typeof(PawnPatches), nameof(PawnPatches.ExitMapFinalizer))
        );
        s_harmony.Patch(
            AccessTools.Method(typeof(Trait), nameof(Trait.TipString), new[] { typeof(Pawn) }),
            postfix: new HarmonyMethod(typeof(TraitPatches), nameof(TraitPatches.TipStringPostfix))
        );
        Log.Message("[HomosexualPrecepts] Harmony patches applied.");
    }
}
