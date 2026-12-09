using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public sealed class MulexMatchsticks : RelicModel
{
    private const string ArtPath = "res://MultiplayerExtedned/images/relics/matchsticks.png";
    private const int HpThreshold = 25;
    private const int CardsPerStrength = 3;
    private int _strengthApplied;
    private int _allyExhaustsThisCombat;

    public override RelicRarity Rarity => RelicRarity.Shop;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar(nameof(HpThreshold), HpThreshold), new DynamicVar(nameof(CardsPerStrength), CardsPerStrength)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    // Retained for runs saved with the original card-play effect.
    [SavedProperty]
    public int AllyCardsPlayed { get; set; }

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override Task AfterRoomEntered(AbstractRoom room) =>
        room is CombatRoom ? UpdateStrength() : Task.CompletedTask;

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta) =>
        creature == Owner.Creature && CombatManager.Instance.IsInProgress
            ? UpdateStrength() : Task.CompletedTask;

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner == Owner || !CombatManager.Instance.IsInProgress)
            return Task.CompletedTask;

        _allyExhaustsThisCombat++;
        return UpdateStrength();
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _strengthApplied = 0;
        _allyExhaustsThisCombat = 0;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    private async Task UpdateStrength()
    {
        var owner = Owner.Creature;
        if (!owner.IsAlive || owner.CombatState is null)
            return;

        bool active = owner.CurrentHp < HpThreshold;
        Status = active ? RelicStatus.Active : RelicStatus.Normal;
        int strength = active ? _allyExhaustsThisCombat / CardsPerStrength : 0;
        int change = strength - _strengthApplied;
        if (change == 0)
            return;

        _strengthApplied = strength;
        Flash();
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), owner, change, owner, null);
    }
}
