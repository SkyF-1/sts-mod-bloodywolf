using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using StsModBloodywolf.Scripts.Pools;

namespace StsModBloodywolf.Scripts.Cards;

public sealed class HemAndHaw : BloodywolfCardModel
{/// 支支吾吾
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(2)
    };
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword> { CardKeyword.Exhaust };
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new List<IHoverTip> { HoverTipFactory.Static(StaticHoverTip.Transform) };
    public override string PortraitPath => AssetProfile.PortraitPath!;

	public HemAndHaw()
		: base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
	{
	}

	protected override async Task OnPlayEffect(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> picked = (await CardSelectCmd.FromHand(
            prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 0, base.DynamicVars.Cards.IntValue),
            context: choiceContext, player: base.Owner, filter: card => card.IsTransformable, source: this)).ToList();
        if (picked.Count == 0)
        {
            return;
        }

        // 随机变化规则沿用原版，随机数与原版“熵”能力一致
        IEnumerable<CardPileAddResult> results = await CardCmd.Transform(
            picked.Select(card => new CardTransformation(card)),
            base.Owner.RunState.Rng.CombatCardSelection);
        foreach (CardPileAddResult result in results)
        {
            result.cardAdded.EnergyCost.SetThisCombat(0);
        }
    }

	protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
