using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexCuriousBigBox : RelicModel
{
    private const int PickupGold = 25;
    private const int RelicsPerPlayer = 2;
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/neows_bargain.png";

    // Retained for runs saved with the original Wax Relic effect.
    [SavedProperty]
    public int CombatsSeen { get; set; }

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new GoldVar(PickupGold), new DynamicVar("Relics", RelicsPerPlayer)];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        await PlayerCmd.GainGold(PickupGold, Owner);

        foreach (var player in Owner.RunState.Players.Where(player => player != Owner))
        {
            for (int i = 0; i < RelicsPerPlayer; i++)
            {
                var relic = RelicFactory.PullNextRelicForRewardFromFront(player);
                await RelicCmd.Obtain(relic.ToMutable(), player);
            }
        }
    }
}

[HarmonyPatch(typeof(Neow), "PositiveOptions", MethodType.Getter)]
internal static class CuriousBigBoxNeowPoolPatch
{
    [HarmonyPostfix]
    private static void AddCuriousBigBox(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        if (__instance.Owner is { } owner && owner.RunState.Players.Count <= 1)
            return;

        __result = __result.Append(GoldBrickNeowPoolPatch.CreateOption<MulexCuriousBigBox>(__instance));
    }
}
