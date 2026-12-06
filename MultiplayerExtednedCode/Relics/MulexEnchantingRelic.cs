using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

public abstract class MulexEnchantingRelic<T> : RelicModel where T : EnchantmentModel
{
    protected abstract string ArtPath { get; }
    public override RelicRarity Rarity => RelicRarity.Shop;
    public override bool HasUponPickupEffect => true;
    public override string PackedIconPath => ArtPath;
    protected override string PackedIconOutlinePath => ArtPath;
    protected override string BigIconPath => ArtPath;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ModelDb.Enchantment<T>().HoverTip];

    protected override bool IsAllowedInternal(IRunState runState) => runState.Players.Count > 1;

    public override async Task AfterObtained()
    {
        var enchantment = ModelDb.Enchantment<T>();
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromDeckForEnchantment(Owner, enchantment, 1, prefs)).FirstOrDefault();
        if (selected is not null)
            CardCmd.Enchant<T>(selected, 1);
    }
}
