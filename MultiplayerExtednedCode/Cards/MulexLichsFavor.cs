using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexLichsFavor : CardModel
{
    public MulexLichsFavor() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
    {
    }

    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/lichs_favor.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/lichs_favor_large.png";
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(9), new PowerVar<IntangiblePower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<IntangiblePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target?.Player is not { } ally || ally == Owner || target.IsDead)
            return;

        var caster = Owner.Creature;
        await CreatureCmd.Damage(choiceContext, caster, DynamicVars.HpLoss.BaseValue,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, cardPlay);
        await PowerCmd.Apply<IntangiblePower>(choiceContext, target,
            DynamicVars[nameof(IntangiblePower)].BaseValue, caster, this);
    }

    protected override void OnUpgrade() => DynamicVars.HpLoss.UpgradeValueBy(-2);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class LichsFavorRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexLichsFavor));
}
