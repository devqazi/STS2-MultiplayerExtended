using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexCuriousBigBox : RelicModel
{
    private const int MaxHpLoss = 23;
    private const int RelicsPerPlayer = 3;
    private const int CombatsPerMelt = 3;
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/neows_bargain.png";

    [SavedProperty]
    public int CombatsSeen { get; set; }

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new MaxHpVar(MaxHpLoss), new DynamicVar("Relics", RelicsPerPlayer)];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        int maxHpLoss = Math.Clamp(Owner.Creature.MaxHp - 1, 0, MaxHpLoss);
        if (maxHpLoss > 0)
            await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), Owner.Creature, maxHpLoss, null);

        foreach (var player in Owner.RunState.Players)
        {
            for (int i = 0; i < RelicsPerPlayer; i++)
            {
                var relic = RelicFactory.PullNextRelicForRewardFromFront(player).ToMutable();
                relic.IsWax = true;
                await RelicCmd.Obtain(relic, player);
            }
        }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        CombatsSeen++;
        if (CombatsSeen % CombatsPerMelt != 0)
            return;

        foreach (var player in Owner.RunState.Players)
        {
            if (player.Relics.OfType<ToyBox>().Any())
                continue;

            var waxRelic = player.Relics.FirstOrDefault(relic => relic is { IsWax: true, IsMelted: false });
            if (waxRelic != null)
                await RelicCmd.Melt(waxRelic);
        }
    }
}

[HarmonyPatch(typeof(Neow), "CurseOptions", MethodType.Getter)]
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
