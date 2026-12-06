using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexPinecone : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/pinecone.png";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2), new PowerVar<TenderPower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<TenderPower>()];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task BeforeCombatStart()
    {
        var owner = Owner.Creature;
        Flash();
        await PowerCmd.Apply<TenderPower>(new ThrowingPlayerChoiceContext(), owner,
            DynamicVars[nameof(TenderPower)].BaseValue, owner, null);
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> creatures,
        ICombatState combatState)
    {
        var owner = Owner.Creature;
        if (side != CombatSide.Player || owner.IsDead || !creatures.Contains(owner))
            return;

        // Sai's side-turn hook runs after player setup, so the ally's energy reset has already run.
        var allies = combatState.GetTeammatesOf(owner)
            .Where(creature => creature != owner && creature.IsAlive && creature.IsPlayer)
            .ToArray();
        if (allies.Length == 0)
            return;

        var ally = Owner.RunState.Rng.CombatTargets.NextItem(allies)!.Player!;
        Flash();
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, ally);
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class PineConeRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexPinecone));
}
