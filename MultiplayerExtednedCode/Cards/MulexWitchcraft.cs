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

            var compatible = GetEnchantments(card)
                .Where(option => option.Enchantment.CanEnchant(card))
                .ToArray();
            if (compatible.Length == 0)
                continue;

            var (enchantment, amount) = compatible[rng.NextInt(compatible.Length)];
            CardCmd.Enchant(enchantment.ToMutable(), card, amount);
        }

        return Task.CompletedTask;
    }

    private static IEnumerable<(EnchantmentModel Enchantment, int Amount)> GetEnchantments(CardModel card)
    {
        if (card.Type is not (CardType.Attack or CardType.Skill or CardType.Power))
            yield break;

        yield return (ModelDb.Enchantment<Adroit>(), 3);
        yield return (ModelDb.Enchantment<Swift>(), 2);
        yield return (ModelDb.Enchantment<Steady>(), 1);
        yield return (ModelDb.Enchantment<PerfectFit>(), 1);

        if (card.Type == CardType.Attack)
        {
            yield return (ModelDb.Enchantment<Vigorous>(), 5);
            yield return (ModelDb.Enchantment<Sharp>(), 3);
            yield return (ModelDb.Enchantment<Instinct>(), 1);
            yield return (ModelDb.Enchantment<Corrupted>(), 1);
            yield return (ModelDb.Enchantment<Momentum>(), 3);
        }
        else if (card.Type == CardType.Skill && card.GainsBlock)
        {
            yield return (ModelDb.Enchantment<Nimble>(), 3);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class WitchcraftRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexWitchcraft));
}
