using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexSplurge : CardModel
{
    public MulexSplurge() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/splurge.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/splurge_large.png";
    internal const int Price = 5;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(Price), new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MulexSplurgePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

public sealed class MulexSplurgePower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Wait until teammates have reset their energy for the turn.
    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || Owner.CombatState is not { } combat)
            return;

        for (int i = 0; i < Amount; i++)
        {
            var buyers = combat.Players.Where(p => p.Creature.IsAlive && p.Gold >= MulexSplurge.Price).ToArray();
            if (buyers.Length == 0)
                return;

            var buyer = player.RunState.Rng.CombatTargets.NextItem(buyers)!;
            Flash();
            await PlayerCmd.LoseGold(MulexSplurge.Price, buyer);
            await PlayerCmd.GainEnergy(1, buyer);
        }
    }
}

[HarmonyPatch(typeof(PowerModel), nameof(PowerModel.PackedIconPath), MethodType.Getter)]
internal static class SplurgeIconPatch
{
    [HarmonyPostfix]
    private static void UseSplurgeIcon(PowerModel __instance, ref string __result)
    {
        if (__instance is MulexSplurgePower)
            __result = "res://MultiplayerExtedned/images/powers/splurge_power_small.png";
    }
}

[HarmonyPatch(typeof(PowerModel), nameof(PowerModel.ResolvedBigIconPath), MethodType.Getter)]
internal static class SplurgeLargeIconPatch
{
    [HarmonyPostfix]
    private static void UseSplurgeIcon(PowerModel __instance, ref string __result)
    {
        if (__instance is MulexSplurgePower)
            __result = "res://MultiplayerExtedned/images/powers/splurge_power.png";
    }
}
