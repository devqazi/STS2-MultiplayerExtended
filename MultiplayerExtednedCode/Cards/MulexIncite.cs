using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexIncite : CardModel
{
    public MulexIncite() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/incite.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/incite_large.png";
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Replay", 3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target?.Player is not { } ally || ally == Owner)
            return Task.CompletedTask;

        var eligible = PileType.Hand.GetPile(ally).Cards
            .Where(card => card.Type != CardType.Curse &&
                !card.Keywords.Contains(CardKeyword.Unplayable))
            .ToArray();
        if (eligible.Length == 0)
            return Task.CompletedTask;

        var nonStatuses = eligible.Where(card => card.Type != CardType.Status).ToArray();
        var card = Owner.RunState.Rng.CombatCardSelection.NextItem(nonStatuses.Length > 0 ? nonStatuses : eligible);
        if (card is not null)
        {
            card.BaseReplayCount += DynamicVars["Replay"].IntValue;
            CardCmd.Preview(card);
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class InciteRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexIncite));
}
