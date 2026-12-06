using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;
using MultiplayerExtedned.MultiplayerExtednedCode.Cards;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexNeowsVengeance : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/neows_vengeance.png";

    internal int HpLossInstances { get; private set; }

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<MulexNeowsWrath>();

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        var card = Owner.RunState.CreateCard<MulexNeowsWrath>(Owner);
        CardCmd.PreviewCardPileAdd([await CardPileCmd.Add(card, PileType.Deck)], 2f);
    }

    public override Task BeforeCombatStart()
    {
        HpLossInstances = 0;
        return Task.CompletedTask;
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (delta < 0 && creature.CombatState != null)
            HpLossInstances++;

        return Task.CompletedTask;
    }
}

[HarmonyPatch(typeof(Neow), "PositiveOptions", MethodType.Getter)]
internal static class NeowsVengeancePoolPatch
{
    [HarmonyPostfix]
    private static void AddVengeance(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        if (__instance.Owner is { } owner && owner.RunState.Players.Count > 1)
            __result = __result.Append(GoldBrickNeowPoolPatch.CreateOption<MulexNeowsVengeance>(__instance));
    }
}
