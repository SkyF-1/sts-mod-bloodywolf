using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using StsModBloodywolf.Scripts.Pools;

namespace StsModBloodywolf.Scripts.Cards;

public sealed class BringItOn : BloodywolfCardModel
{/// 要打就来
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword> { CardKeyword.Exhaust };
    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(3)
    };
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new List<IHoverTip> { HoverTipFactory.FromCard<IBiteYou>() };
    public override string PortraitPath => AssetProfile.PortraitPath!;

    public BringItOn()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.None)
    {
    }

    protected override async Task OnPlayEffect(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int max = base.DynamicVars.Cards.IntValue;
        // 每名玩家依次选自己手牌里的牌；其他玩家在自己的客户端上选，其余客户端等待结果回传
        foreach (Player player in base.CombatState.Players.Where(player => player.Creature.IsAlive))
        {
            List<CardModel> picked = (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 0, max),
                context: choiceContext, player: player, filter: card => card.IsTransformable, source: this)).ToList();
            if (picked.Count == 0)
            {
                continue;
            }

            // 变化要求替换牌与原牌归属相同，因此用选牌的玩家来创建我咬死你
            IEnumerable<CardTransformation> transformations = picked.Select(card =>
                new CardTransformation(card, base.CombatState.CreateCard<IBiteYou>(player)));
            await CardCmd.Transform(transformations, null);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(2m);
    }
}
