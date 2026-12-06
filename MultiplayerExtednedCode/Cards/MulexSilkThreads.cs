using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

public sealed class MulexSilkThreads : CardModel
{
    public MulexSilkThreads() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override string PortraitPath => "res://MultiplayerExtedned/images/cards/silk_threads.png";
    protected override string PortraitPngPath => "res://MultiplayerExtedned/images/cards/silk_threads_large.png";
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7, ValueProp.Move), new DynamicVar("Increase", 3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        DynamicVars.Block.BaseValue += DynamicVars["Increase"].BaseValue;
    }

    protected override CardLocation GetResultLocationForCardPlay() =>
        AllyCardTransfer.ToRandomAlly(this, base.GetResultLocationForCardPlay());

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);
}

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class SilkThreadsRegistrationPatch
{
    [HarmonyPostfix]
    private static void EnsureRegistered() => ModelDb.Inject(typeof(MulexSilkThreads));
}
