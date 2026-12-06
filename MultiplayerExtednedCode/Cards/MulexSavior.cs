using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexSavior : CardModel
{
    private const int DiscountPerStep = 2;
    private const int MissingHpPerStep = 17;

    public MulexSavior() : base(9, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/savior.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/savior_rare_large.png";
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<RegenPower>(7), new DynamicVar("Discount", DiscountPerStep), new DynamicVar("MissingHp", MissingHpPerStep)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RegenPower>()];

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal cost, out decimal modifiedCost)
    {
        modifiedCost = cost;
        if (card != this)
            return false;

        var creature = Owner.Creature;
        var missingHp = creature.MaxHp - creature.CurrentHp;
        var discount = missingHp / MissingHpPerStep * DiscountPerStep;
        modifiedCost = Math.Max(0, cost - discount);
        return modifiedCost != cost;
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal amount)
    {
        if (creature == Owner.Creature)
            InvokeEnergyCostChanged();

        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { IsAlive: true, Player: { } ally } target || ally == Owner)
            return;

        await PowerCmd.Apply<RegenPower>(choiceContext, target,
            DynamicVars[nameof(RegenPower)].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-2);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class SaviorRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexSavior));
}
