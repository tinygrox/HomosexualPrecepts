using System;
using System.Collections.Generic;
using Verse;

namespace HomosexualPrecepts.HarmonyPatches;

// 因为 Pawn.ExitMap 离开地图会固定触发 Notify_MemberLost 会导致添加的特性被移除
public static class PawnPatches
{
    private static readonly HashSet<int> s_pawnsExitingMap = new HashSet<int>();

    // 只要有 Pawn 调用 ExitMap 就先加入到表中
    public static void ExitMapPrefix(Pawn __instance)
    {
        if (__instance != null)
        {
            s_pawnsExitingMap.Add(__instance.thingIDNumber);
        }
    }

    // 然后 ExitMap 结束后清空一下一面造成污染
    public static Exception ExitMapFinalizer(Pawn __instance, Exception __exception)
    {
        if (__instance != null)
        {
            s_pawnsExitingMap.Remove(__instance.thingIDNumber);
        }
        return __exception;
    }

    public static bool IsPawnExitingMap(Pawn pawn)
    {
        return pawn != null && s_pawnsExitingMap.Contains(pawn.thingIDNumber);
    }
}
