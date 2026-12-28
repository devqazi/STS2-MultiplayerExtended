using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexFinalBlow : CardModel
{
    public MulexFinalBlow() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/final_blow.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/final_blow_large.png";
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat)
            return;

        var living = combat.PlayerCreatures.Concat(combat.Enemies).Where(c => c.IsAlive).ToArray();
        if (living.Length == 0)
            return;

        int lowest = living.Min(c => c.CurrentHp);
        var tied = living.Where(c => c.CurrentHp == lowest).ToArray();
        var target = tied.Length == 1 ? tied[0] : Owner.RunState.Rng.CombatTargets.NextItem(tied)!;
        await CreatureCmd.Kill(target, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
