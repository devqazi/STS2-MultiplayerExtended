using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Nodes.Potions;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexCopperLadle : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/copper_ladle.png";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPotion<EntropicBrew>()];

    public override async Task AfterObtained()
    {
        if (Owner.MaxPotionCount > 0)
        {
            // A full belt has no room to relocate the potion in the removed slot.
            if (!Owner.HasOpenPotionSlots)
                await PotionCmd.Discard(Owner.PotionSlots[^1]!);

            await PlayerCmd.LoseMaxPotionCount(1, Owner);
        }

        foreach (var player in Owner.RunState.Players)
        {
            int emptySlots = player.PotionSlots.Count(potion => potion is null);
            for (int i = 0; i < emptySlots; i++)
                await PotionCmd.TryToProcure<EntropicBrew>(player);
        }
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class CopperLadleRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexCopperLadle));
}

// The base UI grows its holder list but does not shrink it after a slot loss.
[HarmonyPatch(typeof(NPotionContainer), "GrowPotionHolders")]
internal static class CopperLadlePotionSlotsPatch
{
    [HarmonyPrepare]
    private static bool SupportsHolderList() =>
        AccessTools.Field(typeof(NPotionContainer), "_holders")?.FieldType == typeof(List<NPotionHolder>)
        && AccessTools.Method(typeof(NPotionContainer), "GrowPotionHolders", [typeof(int)]) != null;

    [HarmonyPrefix]
    private static void SyncRemovedSlot(int __0, List<NPotionHolder> ____holders)
    {
        int newCount = __0;
        var holders = ____holders;
        if (holders.Count != newCount + 1)
            return;

        var last = holders[newCount];
        var removed = last;
        if (last.Potion is { } potion)
        {
            // Follow the actual destination chosen by the game for the displaced potion.
            int destination = potion.Model.Owner.GetPotionSlotIndex(potion.Model);
            if (destination < 0 || destination >= newCount || holders[destination].HasPotion)
                return;

            removed = holders[destination];
            holders[destination] = last;
            last.GetParent().MoveChild(last, removed.GetIndex());
        }

        holders.RemoveAt(newCount);
        removed.QueueFree();
    }
}
