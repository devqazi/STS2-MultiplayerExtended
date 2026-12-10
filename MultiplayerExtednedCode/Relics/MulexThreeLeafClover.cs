using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Odds;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexThreeLeafClover : RelicModel
{
    private const int RoomsPerChest = 3;
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/three_leaf_clover.png";

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    internal static bool IsChestDue(IRunState runState)
    {
        // The incoming map point is recorded after the roll. History is shared and saved across acts.
        int visitedUnknownRooms = runState.MapPointHistory.Sum(
            act => act.Count(entry => entry.MapPointType == MapPointType.Unknown));
        return (visitedUnknownRooms + 1) % RoomsPerChest == 0
            && runState.IterateHookListeners(null).OfType<MulexThreeLeafClover>().Any();
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyUnknownMapPointRoomTypes))]
internal static class ThreeLeafCloverRoomTypesPatch
{
    private static readonly IReadOnlySet<RoomType> TreasureOnly = new HashSet<RoomType> { RoomType.Treasure };

    [HarmonyPostfix]
    private static void GuaranteeTreasure(IRunState runState, ref IReadOnlySet<RoomType> __result)
    {
        if (MulexThreeLeafClover.IsChestDue(runState))
            __result = TreasureOnly;
    }
}

[HarmonyPatch(typeof(UnknownMapPointOdds), nameof(UnknownMapPointOdds.Roll))]
internal static class ThreeLeafCloverFirstRunPatch
{
    [HarmonyPostfix]
    private static void ApplyToScriptedFirstRunRoom(IRunState runState, ref RoomType __result)
    {
        // The first-run tutorial can return before invoking the relic hooks.
        if (__result != RoomType.Treasure && runState.Players.Count > 1 &&
            runState.UnlockState.NumberOfRuns == 0 && MulexThreeLeafClover.IsChestDue(runState))
        {
            __result = RoomType.Treasure;
        }
    }
}

[HarmonyPatch(typeof(Neow), "PositiveOptions", MethodType.Getter)]
internal static class ThreeLeafCloverNeowPoolPatch
{
    [HarmonyPostfix]
    private static void AddClover(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        if (__instance.Owner is { } owner && owner.RunState.Players.Count <= 1)
            return;

        __result = __result.Append(GoldBrickNeowPoolPatch.CreateOption<MulexThreeLeafClover>(__instance));
    }
}

[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
internal static class ThreeLeafCloverFastMpPatch
{
    [HarmonyPrepare]
    private static bool IsEnabled() =>
        CommandLineHelper.HasArg("fastmp") && CommandLineHelper.HasArg("mulex-test-three-leaf-clover");

    [HarmonyPostfix]
    private static void ForceClover(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        if (__instance.Owner is not { } owner || owner.RunState.Players.Count <= 1 || __result.Count == 0)
            return;

        if (!__result.Any(option => option.Relic is MulexThreeLeafClover))
        {
            var options = __result.ToArray();
            options[0] = GoldBrickNeowPoolPatch.CreateOption<MulexThreeLeafClover>(__instance);
            __result = options;
        }

        MainFile.Logger.Info($"FastMP: Three Leaf Clover is offered to player {owner.NetId}.");
    }
}
