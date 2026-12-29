using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexHoldTheLine : CardModel
{
    public MulexHoldTheLine() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/hold_the_line.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/hold_the_line_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PlatingPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var caster = Owner.Creature;
        var combat = caster.CombatState;
        if (combat is null)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, DynamicVars.Cards.IntValue);
        var cards = (await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, prefs, null, this)).ToArray();

        // Capture hand costs before discard effects can change them.
        var plating = cards.Sum(card => card.EnergyCost.CostsX
            ? 0
            : Math.Max(0, card.EnergyCost.GetWithModifiers(CostModifiers.All)));
        await CardCmd.Discard(choiceContext, cards);

        if (plating > 0)
            await PowerCmd.Apply<PlatingPower>(choiceContext,
                combat.Players.Select(player => player.Creature).Where(creature => creature.IsAlive),
                plating, caster, this);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(2);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class HoldTheLineRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexHoldTheLine));
}
