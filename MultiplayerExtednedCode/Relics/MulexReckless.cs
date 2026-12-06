using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.ValueProps;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexReckless : EnchantmentModel
{
    public override bool ShowAmount => false;

    public override bool CanEnchantCardType(CardType cardType) => cardType == CardType.Attack;

    public override decimal EnchantDamageMultiplicative(decimal damage, ValueProp props) =>
        props.IsPoweredAttack() ? 3m : 1m;

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var owner = cardPlay.Player;
        var caster = owner.Creature;
        if (caster.CombatState is not { } combat)
            return;

        var allies = combat.GetTeammatesOf(caster)
            .Where(creature => creature != caster && creature.IsAlive && creature.IsPlayer)
            .ToArray();
        if (allies.Length == 0)
            return;

        var ally = owner.RunState.Rng.CombatTargets.NextItem(allies)!;
        await CreatureCmd.Damage(choiceContext, ally, 3m, ValueProp.Unpowered, caster);
    }
}

[HarmonyPatch(typeof(SaveUtil), nameof(SaveUtil.EnchantmentOrDeprecated))]
internal static class RecklessSaveMigration
{
    [HarmonyPrefix]
    private static void ReplaceLegacyId(ref ModelId id)
    {
        if (id.Category == "ENCHANTMENT" && id.Entry == "MULEX_BLUNT_FORCE")
            id = ModelDb.GetId<MulexReckless>();
    }
}
