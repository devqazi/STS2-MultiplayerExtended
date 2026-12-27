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
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PoisonPower>(3), new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<PoisonPower>()];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> creatures,
        ICombatState combatState)
    {
        var owner = Owner.Creature;
        if (side != CombatSide.Player || owner.IsDead || !creatures.Contains(owner))
            return;

        Flash();
        await PowerCmd.Apply<PoisonPower>(new ThrowingPlayerChoiceContext(), owner,
            DynamicVars[nameof(PoisonPower)].BaseValue, owner, null);

        if (owner.IsDead)
            return;

        foreach (var creature in combatState.PlayerCreatures)
        {
            if (creature.IsAlive)
                await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, creature.Player!);
        }
    }
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class PineConeRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexPinecone));
}
