using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using StsModBloodywolf.Scripts.CombatHistory;

namespace StsModBloodywolf.Scripts.Hooks;

// 为“播报”统计伤害：只计来源为玩家生物、目标不是玩家的伤害；含被格挡部分，不含溢出。
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageGiven))]
internal static class BroadcastDamageHook
{
    [HarmonyPostfix]
    private static void Postfix(Creature? dealer, DamageResult results, Creature target)
    {
        // 宠物的 Player 为空，不计入
        Player? player = dealer?.Player;
        if (player == null || target.Player != null)
        {
            return;
        }

        BroadcastDamageTracker.Record(player, results.TotalDamage);
    }
}
