using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexFineParchment : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/fine_parchment.png";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        var runState = Owner.RunState;
        var allies = runState.Players.Where(player => player != Owner).ToArray();
        if (allies.Length == 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromDeckGeneric(Owner, prefs)).FirstOrDefault();
        if (selected is null)
            return;

        foreach (var ally in allies)
        {
            var copy = (CardModel)selected.ClonePreservingMutability();
            copy.Owner = null!;
            runState.AddCard(copy, ally);

            var result = await CardPileCmd.Add(copy, PileType.Deck);
            if (!result.success)
            {
                copy.RemoveFromState();
                continue;
            }

            if (LocalContext.IsMe(ally))
                CardCmd.PreviewCardPileAdd(result);
            else
                ally.Deck.InvokeCardAddFinished();
        }
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class FineParchmentRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexFineParchment));
}
