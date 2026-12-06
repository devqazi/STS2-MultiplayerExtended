using HarmonyLib;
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
    public MulexHoldTheLine() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/hold_the_line.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/hold_the_line_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<PlatingPower>(6), new PowerVar<StrengthPower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PlatingPower>(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var caster = Owner.Creature;
        var combat = caster.CombatState;
        if (combat is null)
            return;

        await PowerCmd.Apply<PlatingPower>(choiceContext, combat.Allies.Where(ally => ally.IsAlive),
            DynamicVars[nameof(PlatingPower)].BaseValue, caster, this);
        await PowerCmd.Apply<StrengthPower>(choiceContext, combat.Enemies.Where(enemy => enemy.IsAlive),
            DynamicVars.Strength.BaseValue, caster, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class HoldTheLineRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexHoldTheLine));
}
