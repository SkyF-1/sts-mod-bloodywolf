using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using StsModBloodywolf.Scripts.Pools;
using StsModBloodywolf.Scripts.Powers;

namespace StsModBloodywolf.Scripts.Cards;

public sealed class Broadcast : BloodywolfCardModel
{/// 播报
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new PowerVar<BroadcastPower>(4m)
    };
    public override string PortraitPath => AssetProfile.PortraitPath!;

	public Broadcast()
		: base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
	{
	}

	protected override async Task OnPlayEffect(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BroadcastPower>(choiceContext, base.Owner.Creature, base.DynamicVars["BroadcastPower"].BaseValue, base.Owner.Creature, this);
    }

	protected override void OnUpgrade()
    {
        base.DynamicVars["BroadcastPower"].UpgradeValueBy(2m);
    }
}
