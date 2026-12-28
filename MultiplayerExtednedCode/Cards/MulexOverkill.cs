using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexOverkill : CardModel
{
    public MulexOverkill() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/overkill.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/overkill_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Dazed>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat)
            return;

        // Snapshot every hand before any Attack can draw more cards.
        var attacks = combat.Players.Where(p => p.Creature.IsAlive)
            .SelectMany(p => PileType.Hand.GetPile(p).Cards)
            .Where(card => card.Type == CardType.Attack).ToArray();

        foreach (var attack in attacks)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                return;
            if (attack.Owner.Creature.IsDead || attack.Pile?.Type != PileType.Hand)
                continue;

            await CardCmd.AutoPlay(choiceContext, attack, null);
        }

        foreach (var player in combat.Players.Where(p => p.Creature.IsAlive))
        {
            for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
            {
                if (CombatManager.Instance.IsOverOrEnding)
                    return;

                var dazed = combat.CreateCard<Dazed>(player);
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(
                    dazed, PileType.Draw, Owner, CardPilePosition.Random));
            }
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(-1);
}
