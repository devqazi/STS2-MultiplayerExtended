using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexMatchsticks : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/matchsticks.png";
    private const int PlaysPerCopy = 12;
    private const int EnergyDiscount = 1;

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    public override bool ShowCounter => true;
    public override int DisplayAmount => AllyCardsPlayed;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(nameof(PlaysPerCopy), PlaysPerCopy), new DynamicVar(nameof(EnergyDiscount), EnergyDiscount)];

    [SavedProperty]
    public int AllyCardsPlayed { get; set; }

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner == Owner)
            return;

        // Count when the play starts so combat-ending cards also advance the counter.
        AllyCardsPlayed = (AllyCardsPlayed + 1) % PlaysPerCopy;
        InvokeDisplayAmountChanged();
        if (AllyCardsPlayed != 0 || !Owner.Creature.IsAlive || Owner.Creature.CombatState is not { } combat)
            return;

        var copy = (CardModel)card.ClonePreservingMutability();
        copy.Owner = null!;
        copy.ExhaustOnNextPlay = false;
        combat.AddCard(copy, Owner);
        copy.EnergyCost.AddThisCombat(-EnergyDiscount);

        Flash();
        var result = await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
        if (!result.success)
            copy.RemoveFromState();
    }
}
