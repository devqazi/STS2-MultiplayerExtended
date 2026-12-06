using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexSplinters : CardModel
{
    public MulexSplinters() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyAlly)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/echoing_barb.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/echoing_barb_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { IsAlive: true, Player: { } ally } || ally == Owner ||
            Owner.Creature.CombatState is not { } combat)
            return;

        var hand = PileType.Hand.GetPile(ally);
        int exhausted = 0;
        foreach (var card in hand.Cards.ToArray())
        {
            if (card.Pile != hand)
                continue;

            var result = await CardCmd.Exhaust(choiceContext, card, causedByEthereal: false, skipVisuals: false);
            if (result is { success: true })
                exhausted++;
        }

        if (exhausted == 0 || CombatManager.Instance.IsOverOrEnding)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(combat)
            .WithHitCount(exhausted)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class SplintersRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexSplinters));
}
