using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexAshMortar : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/ash_mortar.png";
    private const int ExhaustsPerTrigger = 3;
    private Dictionary<ulong, int>? _exhaustsByAlly;

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;
    public override int DisplayAmount => _exhaustsByAlly?.Values.DefaultIfEmpty().Max() ?? 0;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(nameof(ExhaustsPerTrigger), ExhaustsPerTrigger)];

    // Retained for runs saved with the original transfer effect.
    [SavedProperty]
    public int AllyCardsExhausted { get; set; }

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> creatures, ICombatState combatState)
    {
        ResetCounters();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        ResetCounters();
        return Task.CompletedTask;
    }

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner == Owner || Owner.Creature.IsDead || !CombatManager.Instance.IsInProgress)
            return Task.CompletedTask;

        var counters = _exhaustsByAlly ??= new Dictionary<ulong, int>();
        ulong allyId = card.Owner.NetId;
        int progress = (counters.GetValueOrDefault(allyId) + 1) % ExhaustsPerTrigger;
        counters[allyId] = progress;
        UpdateCounter();
        if (progress != 0)
            return Task.CompletedTask;

        var eligible = PileType.Hand.GetPile(Owner).Cards
            .Where(candidate => candidate.CostsEnergyOrStars(includeGlobalModifiers: true));
        var freeCard = Owner.RunState.Rng.CombatCardSelection.NextItem(eligible);
        if (freeCard is not null)
        {
            Flash();
            // Keep both discounts if the card returns to hand this turn.
            freeCard.EnergyCost.SetThisTurn(0);
            freeCard.SetStarCostThisTurn(0);
        }

        return Task.CompletedTask;
    }

    private void ResetCounters()
    {
        _exhaustsByAlly = null;
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        Status = DisplayAmount == ExhaustsPerTrigger - 1 ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }
}
