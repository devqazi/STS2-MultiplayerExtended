using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexThreeLeafClover : RelicModel
{
    private const int BonusGold = 50;
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/three_leaf_clover.png";

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>()];

    private bool IsUnknownRoom => Owner.RunState.CurrentMapPoint?.PointType == MapPointType.Unknown;

    public override async Task BeforeCombatStart()
    {
        if (!IsUnknownRoom || Owner.Creature.CombatState is not { } combat)
            return;

        Flash();
        var context = new ThrowingPlayerChoiceContext();
        foreach (var enemy in combat.Enemies.ToArray())
        {
            await PowerCmd.Remove<ArtifactPower>(enemy);
            await PowerCmd.Apply<WeakPower>(context, enemy, 1m, Owner.Creature, null);
            await PowerCmd.Apply<VulnerablePower>(context, enemy, 1m, Owner.Creature, null);
        }
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (!IsUnknownRoom || room is not CombatRoom)
            return false;

        // Each Clover contributes a separate reward to every player's combat rewards.
        rewards.Add(new GoldReward(BonusGold, player));
        return true;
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
