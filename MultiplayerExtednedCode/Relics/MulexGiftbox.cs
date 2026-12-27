using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexGiftbox : RelicModel
{
    private const int RelicCount = 3;
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/giftbox.png";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(nameof(RelicCount), RelicCount)];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        var ally = Owner.RunState.Players
            .Where(player => player != Owner)
            .MinBy(player => player.Gold);
        if (ally is null)
            return;

        for (int i = 0; i < RelicCount; i++)
        {
            var reward = RelicFactory.PullNextRelicForRewardFromFront(ally);
            await RelicCmd.Obtain(reward.ToMutable(), ally);
        }
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class GiftBoxRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexGiftbox));
}
