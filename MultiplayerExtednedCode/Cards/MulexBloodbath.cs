using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexBloodbath : CardModel
{
    private const ValueProp HpLossProps = ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move;

    public MulexBloodbath() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/bloodbath.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/bloodbath_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new HpLossVar(3), new DamageVar(9, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat)
            return;

        // Bound the loop if both sides prevent damage or HP loss indefinitely.
        for (int i = 0; i < 99_999 && !CombatManager.Instance.IsOverOrEnding; i++)
        {
            var players = combat.PlayerCreatures.Where(c => c.IsAlive).ToArray();
            var enemies = combat.HittableEnemies.ToArray();
            if (players.Length == 0 || enemies.Length == 0)
                return;

            var victim = Owner.RunState.Rng.CombatTargets.NextItem(players)!;
            await CreatureCmd.Damage(choiceContext, victim, DynamicVars.HpLoss.BaseValue,
                HpLossProps, this, cardPlay);
            if (players.Any(c => c.IsDead) || enemies.Any(c => c.IsDead) || CombatManager.Instance.IsOverOrEnding)
                return;

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .TargetingAllOpponents(combat)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
            if (players.Any(c => c.IsDead) || enemies.Any(c => c.IsDead))
                return;
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
