using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexGoldBrick : RelicModel
{
    internal const int ShopItemsRemoved = 5;
    private const int PickupGold = 150;
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/gold_brick.png";

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new GoldVar(PickupGold), new DynamicVar(nameof(ShopItemsRemoved), ShopItemsRemoved)];

    [SavedProperty]
    public bool IsUsed { get; set; }

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        foreach (var player in Owner.RunState.Players)
        {
            await PlayerCmd.GainGold(PickupGold, player);
        }
    }
}

[HarmonyPatch(typeof(Neow), "PositiveOptions", MethodType.Getter)]
internal static class GoldBrickNeowPoolPatch
{
    private static readonly Func<AncientEventModel, RelicModel, string, EventOption> CreateRelicOption =
        AccessTools.MethodDelegate<Func<AncientEventModel, RelicModel, string, EventOption>>(
            AccessTools.Method(typeof(AncientEventModel), "RelicOption", [typeof(RelicModel), typeof(string)]));

    [HarmonyPostfix]
    private static void AddGoldBrick(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        if (__instance.Owner is { } owner && owner.RunState.Players.Count <= 1)
        {
            return;
        }

        __result = __result.Append(CreateOption<MulexGoldBrick>(__instance));
    }

    internal static EventOption CreateOption<T>(Neow neow) where T : RelicModel =>
        CreateRelicOption(neow, ModelDb.Relic<T>().ToMutable(), "INITIAL");
}
