using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexShotgunShell : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/shotgun_shell_icon.png";
    private const int AttacksPerReplay = 24;

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    public override bool ShowCounter => true;
    public override int DisplayAmount => AttacksPlayed;

    [SavedProperty]
    public int AttacksPlayed { get; set; }

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    internal bool CountAttack()
    {
        AttacksPlayed = (AttacksPlayed + 1) % AttacksPerReplay;
        InvokeDisplayAmountChanged();
        if (AttacksPlayed != 0)
            return false;

        Flash();
        return true;
    }
}

[HarmonyPatch(typeof(CardModel), "GeneratePlayCount")]
internal static class ShotgunShellReplayPatch
{
    [HarmonyPostfix]
    private static void CountPlayedAttack(CardModel __instance, ref Task<int> __result)
    {
        if (__instance.Type != CardType.Attack)
            return;

        var shells = __instance.Owner.RunState.Players
            .SelectMany(player => player.Relics.OfType<MulexShotgunShell>())
            .Where(shell => !shell.IsMelted)
            .ToArray();
        if (shells.Length != 0)
            __result = AddReplays(__result, __instance, shells);
    }

    private static async Task<int> AddReplays(Task<int> original, CardModel card, MulexShotgunShell[] shells)
    {
        var count = await original;
        if (count <= 0 || card.Owner.Creature.IsDead)
            return count;

        return count + shells.Count(shell => shell.CountAttack());
    }
}
