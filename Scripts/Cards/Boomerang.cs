using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using StsModBloodywolf.Scripts.Commands;
using StsModBloodywolf.Scripts.DynamicVars;
using StsModBloodywolf.Scripts.Pools;

namespace StsModBloodywolf.Scripts.Cards;

public sealed class Boomerang : BloodywolfCardModel
{/// 回旋镖
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new TrollVar(5m),
        new CardsVar(1)
    };
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new List<IHoverTip> { HoverTipFactory.FromKeyword(CardKeyword.Retain) };
    public override string PortraitPath => AssetProfile.PortraitPath!;

    public Boomerang()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlayEffect(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await TrollCmd.Troll(base.DynamicVars[TrollVar.Key].BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        // 结算期间本牌不在手牌中，选牌界面天然不含自身
        IEnumerable<CardModel> picked = await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 0, base.DynamicVars.Cards.IntValue),
            context: choiceContext, player: base.Owner, filter: null, source: this);
        foreach (CardModel card in picked)
        {
            CardCmd.ApplySingleTurnRetain(card);
        }
    }

#if STS2_API_0_111_1 || STS2_API_0_114_0
    // 粒子墙同款：打出后返回手牌而非弃牌堆
    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation location = base.GetResultLocationForCardPlay();
        if (location.pileType == PileType.Discard)
        {
            location.pileType = PileType.Hand;
        }
        return location;
    }
#else
#error Unsupported Sts2ApiCompat. Add an explicit Boomerang result-location branch.
#endif

    protected override void OnUpgrade()
    {
        base.DynamicVars[TrollVar.Key].UpgradeValueBy(2m);
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
