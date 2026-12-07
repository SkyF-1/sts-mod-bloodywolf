using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using StsModBloodywolf.Scripts.CombatHistory;

namespace StsModBloodywolf.Scripts.Powers;

public sealed class BroadcastPower : BloodywolfPowerModel
{
	public override PowerType Type => PowerType.Buff;

	public override PowerStackType StackType => PowerStackType.Counter;

	public override string? CustomIconPath => AssetProfile.IconPath!;
	public override string? CustomBigIconPath => AssetProfile.BigIconPath!;

	public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
	{
		if (side != base.Owner.Side)
		{
			return;
		}

		// 本场战斗累计伤害最高的玩家；没人造成过伤害则不触发
		Player? topDealer = BroadcastDamageTracker.GetTopDealer(base.CombatState);
		if (topDealer == null)
		{
			return;
		}

		Flash();
		await PowerCmd.Apply<StrengthPower>(choiceContext, topDealer.Creature, Amount, base.Owner, null);
	}
}
