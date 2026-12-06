using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexFeeder : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/feeder.png";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RegenPower>(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RegenPower>()];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task BeforeCombatStart()
    {
        var owner = Owner.Creature;
        if (owner.CombatState is not { } combat)
            return;

        var ally = combat.GetTeammatesOf(owner)
            .Where(creature => creature != owner && creature.IsPlayer && creature.IsAlive)
            .OrderBy(creature => creature.CurrentHp)
            .FirstOrDefault();
        if (ally is null)
            return;

        Flash();
        await PowerCmd.Apply<RegenPower>(new ThrowingPlayerChoiceContext(), ally,
            DynamicVars[nameof(RegenPower)].BaseValue, owner, null);
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class FeederRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexFeeder));
}
