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
using MegaCrit.Sts2.Core.ValueProps;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexPliers : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/pliers.png";
    private const string DamageThreshold = "DamageThreshold";

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(DamageThreshold, 12), new PowerVar<StrengthPower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        var owner = Owner.Creature;
        // This hook receives each resolved hit, including hits that kill the target.
        if (!CombatManager.Instance.IsInProgress || !owner.IsAlive || target == owner ||
            !target.IsPlayer || target.Side != owner.Side ||
            result.UnblockedDamage <= DynamicVars[DamageThreshold].BaseValue)
            return;

        Flash();
        await PowerCmd.Apply<StrengthPower>(choiceContext, owner, DynamicVars.Strength.BaseValue, owner, null);
    }
}
