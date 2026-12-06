using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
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

    public override async Task AfterObtained()
    {
        foreach (var player in Owner.RunState.Players)
        {
            int emptySlots = player.PotionSlots.Count(potion => potion is null);
            if (emptySlots == 0)
                continue;

            var potions = PotionFactory.CreateRandomPotionsOutOfCombat(player, emptySlots,
                player.PlayerRng.NonCombatGeneration);
            foreach (var potion in potions)
                await PotionCmd.TryToProcure(potion.ToMutable(), player);
        }
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class CopperLadleRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexCopperLadle));
}
