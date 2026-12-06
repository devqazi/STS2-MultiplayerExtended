using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexWildBerries : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/wild_berries.png";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        var choiceContext = new ThrowingPlayerChoiceContext();
        foreach (var player in Owner.RunState.Players)
        {
            var creature = player.Creature;
            int maxHpLoss = Math.Clamp(creature.MaxHp - 1, 0, 7);
            if (maxHpLoss > 0)
                await CreatureCmd.LoseMaxHp(choiceContext, creature, maxHpLoss, null);

            int missingHp = creature.MaxHp - creature.CurrentHp;
            if (missingHp > 0)
                await CreatureCmd.Heal(creature, missingHp);
        }
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class WildBerriesRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexWildBerries));
}
