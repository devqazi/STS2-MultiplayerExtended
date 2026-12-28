using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexLudomania : CardModel
{
    public MulexLudomania() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/ludomania.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/ludomania_large.png";

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat)
            return;

        foreach (var player in combat.Players)
        {
            if (CombatManager.Instance.IsOverOrEnding || player.Creature.IsDead)
                continue;

            int slots = 10 - PileType.Hand.GetPile(player).Cards.Count;
            if (slots <= 0)
                continue;

            var pool = ModelDb.CardPool<ColorlessCardPool>()
                .GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint);
            var cards = CardFactory.GetDistinctForCombat(player, pool, slots, Owner.RunState.Rng.CombatCardGeneration);
            await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, creator: Owner);
        }
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
