using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexMisdirection : CardModel
{
    public MulexMisdirection() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/conspire.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/conspire_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target?.Player is not { } ally || ally == Owner)
            return;

        var drawPile = PileType.Draw.GetPile(Owner);
        int maxCount = Math.Min(DynamicVars.Cards.IntValue, drawPile.Cards.Count);
        if (maxCount == 0 || ally.Creature.IsDead)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, maxCount);
        var selected = await CardSelectCmd.FromCombatPile(choiceContext, drawPile, Owner, prefs);
        if (ally.Creature.IsDead)
            return;

        var transfers = selected.Where(card => card.Pile == drawPile)
            .Select(card => (Original: card, Copy: card.CreateCloneForPlayer(ally))).ToArray();
        if (transfers.Length == 0)
            return;

        var results = await CardPileCmd.AddGeneratedCardsToCombat(
            transfers.Select(transfer => transfer.Copy), PileType.Hand, Owner);
        var added = results.Where(result => result.success).Select(result => result.cardAdded).ToHashSet();
        var moved = new List<CardModel>();
        foreach (var (original, copy) in transfers)
        {
            if (added.Contains(copy))
                moved.Add(original);
            else
                copy.RemoveFromState();
        }

        if (moved.Count == 0)
            return;

        await CardPileCmd.RemoveFromCombat(moved);
        foreach (var card in moved)
            PlayAllyCardFlight(card, ally.Creature);

        await Cmd.Wait(0.4f);
    }

    private void PlayAllyCardFlight(CardModel card, Creature recipient)
    {
        if (LocalContext.IsMe(recipient.Player) || NCombatRoom.Instance is not { } room ||
            room.GetCreatureNode(Owner.Creature) is not { } casterNode ||
            recipient.GetVfxContainer() is not { } container)
            return;

        // Draw-pile cards have no on-table node for the native ally-flight effect to animate.
        var visual = NCard.Create(card);
        if (visual is null)
            return;

        container.AddChild(visual);
        visual.UpdateVisuals(PileType.Play, CardPreviewMode.Normal);
        visual.GlobalPosition = NCard.FindOnTable(this, PileType.Play)?.GlobalPosition ?? casterNode.VfxSpawnPosition;

        var flight = NCardFlyVfx.Create(visual, recipient, Owner.Character.TrailPath);
        if (flight is null)
            visual.QueueFree();
        else
            room.CombatVfxContainer.AddChild(flight);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class MisdirectionRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexMisdirection));
}
