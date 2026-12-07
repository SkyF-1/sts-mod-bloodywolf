using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using StsModBloodywolf.Scripts.Pools;

namespace StsModBloodywolf.Scripts.Cards;

public sealed class Unicycle : BloodywolfCardModel
{/// 独轮车
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>
    {
        new CardsVar(1)
    };
    public override string PortraitPath => AssetProfile.PortraitPath!;

    public Unicycle()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlayEffect(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 先一次性取出：第一张复制件的出牌记录不应影响后续查找
        List<CardModel> sources = CombatManager.Instance.History.CardPlaysFinished
            .Where(IsTeammatePlay)
            .Select(entry => entry.CardPlay.Card)
            .ToList();
        int count = base.DynamicVars.Cards.IntValue;
        foreach (CardModel source in sources.Skip(Math.Max(0, sources.Count - count)))
        {
            await CardCmd.AutoPlay(choiceContext, source.CreateDupeCompat(base.Owner), null);
        }
    }

    // 跳过复制件和独轮车自身：否则两张独轮车会互相复制、无限循环
    private bool IsTeammatePlay(CardPlayFinishedEntry entry)
    {
        return entry.CardPlay.Player != null
            && entry.CardPlay.Player != base.Owner
            && !entry.CardPlay.Card.IsDupe
            && entry.CardPlay.Card is not Unicycle;
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
