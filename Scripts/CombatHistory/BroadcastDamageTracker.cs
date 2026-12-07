using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;

namespace StsModBloodywolf.Scripts.CombatHistory;

/// <summary>
/// 统计一场战斗内各玩家对敌人造成的伤害，供“播报”在回合结束时结算。
/// </summary>
public static class BroadcastDamageTracker
{
    private readonly record struct Entry(int Total, long ReachedAt);

    private static readonly Dictionary<ulong, Entry> _entries = [];
    private static long _sequence;

    /// <summary>记录一次由玩家生物造成、目标不是玩家的伤害。</summary>
    public static void Record(Player player, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _entries.TryGetValue(player.NetId, out Entry current);
        _entries[player.NetId] = new Entry(current.Total + amount, ++_sequence);
    }

    /// <summary>
    /// 本场战斗累计伤害最高的存活玩家，并列时取先达到该伤害值的人；没有任何伤害记录时返回 null。
    /// </summary>
    public static Player? GetTopDealer(ICombatState? combatState)
    {
        if (combatState == null)
        {
            return null;
        }

        Player? top = null;
        Entry topEntry = default;
        foreach (Player player in combatState.Players)
        {
            if (player.Creature.IsAlive
                && _entries.TryGetValue(player.NetId, out Entry entry)
                && entry.Total > 0
                && (top == null
                    || entry.Total > topEntry.Total
                    || (entry.Total == topEntry.Total && entry.ReachedAt < topEntry.ReachedAt)))
            {
                top = player;
                topEntry = entry;
            }
        }
        return top;
    }

    public static void Clear()
    {
        _entries.Clear();
        _sequence = 0;
    }
}
