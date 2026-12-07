using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using StsModBloodywolf.Scripts.Commands;
using StsModBloodywolf.Scripts.DynamicVars;
using StsModBloodywolf.Scripts.Pools;
using StsModBloodywolf.Scripts.Resources;
using STS2RitsuLib.Combat.SecondaryResources;

namespace StsModBloodywolf.Scripts.Cards;

public sealed class LinkMicRanking : BloodywolfCardModel
{/// 连麦排榜
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new TrollVar(5m)
    };
    public override string PortraitPath => AssetProfile.PortraitPath!;

    public LinkMicRanking()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        this.SecondaryCosts().Set(BloodywolfResources.CloutId, SecondaryResourceCost.X());
    }

    protected override async Task OnPlayEffect(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 影响在结算前已经支付，重新计算会得到 0，X 值只能从本次出牌的支付记录里读取
        int x = SecondaryResourcePlayLedgerRuntime.Get(cardPlay).Value(BloodywolfResources.CloutId);
        Rng rng = base.Owner.RunState.Rng.CombatTargets;
        IEnumerable<Creature> opponents = base.CombatState.GetOpponentsOf(base.Owner.Creature);
        for (int i = 0; i < x; i++)
        {
            List<Creature> alive = opponents.Where(creature => creature.IsAlive).ToList();
            if (alive.Count == 0)
            {
                break;
            }
            await TrollCmd.Troll(base.DynamicVars[TrollVar.Key].BaseValue)
                .FromCard(this)
                .Targeting(rng.NextItem(alive)!)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars[TrollVar.Key].UpgradeValueBy(2m);
    }
}
