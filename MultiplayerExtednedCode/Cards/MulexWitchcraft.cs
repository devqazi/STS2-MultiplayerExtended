using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexWitchcraft : CardModel
{
    public MulexWitchcraft() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
    {
    }

    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/witchcraft.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/witchcraft_large.png";
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target?.Player is not { } ally || ally == Owner)
            return Task.CompletedTask;

        var rng = Owner.RunState.Rng.CombatCardSelection;
        foreach (var card in PileType.Hand.GetPile(ally).Cards.ToArray())
        {
            if (card.Enchantment is not null)
                continue;

            var compatible = ModelDb.DebugEnchantments
                .Where(enchantment => enchantment is not DeprecatedEnchantment && enchantment.CanEnchant(card))
                .ToArray();
            if (compatible.Length == 0)
                continue;

            var selected = compatible[rng.NextInt(compatible.Length)];
            CardCmd.Enchant(selected.ToMutable(), card, 1);
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class WitchcraftRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexWitchcraft));
}
