using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MultiplayerExtedned.MultiplayerExtednedCode.Cards;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexBouncy : EnchantmentModel
{
    public override bool ShowAmount => false;

    public override bool CanEnchantCardType(CardType cardType) => cardType is CardType.Attack or CardType.Skill;

    public override bool CanEnchant(CardModel card) =>
        !card.Keywords.Contains(CardKeyword.Exhaust) && base.CanEnchant(card);

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card, bool isAutoPlay, ResourceInfo resources, CardLocation location)
    {
        if (card != Card || location.player != card.Owner || location.pileType == PileType.Exhaust)
            return location;

        return AllyCardTransfer.ToRandomAlly(card, location, requireDiscard: false);
    }
}
