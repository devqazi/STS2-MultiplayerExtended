using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

internal static class AllyCardTransfer
{
    internal static CardLocation ToRandomAlly(CardModel card, CardLocation location, bool requireDiscard = true)
    {
        var owner = card.Owner;
        if ((requireDiscard && location.pileType != PileType.Discard) || owner.Creature.CombatState is not { } combat)
            return location;

        var allies = combat.GetTeammatesOf(owner.Creature)
            .Where(creature => creature.IsAlive && creature.IsPlayer && creature.Player != owner)
            .ToArray();
        if (allies.Length == 0)
            return location;

        var recipient = owner.RunState.Rng.CombatTargets.NextItem(allies)?.Player;
        return recipient is null
            ? location
            : new CardLocation(recipient, PileType.Draw, CardPilePosition.Random);
    }
}
