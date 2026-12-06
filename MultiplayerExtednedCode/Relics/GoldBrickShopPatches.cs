using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

[HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.Setup))]
internal static class GoldBrickShopStockPatch
{
    private static readonly Action<MerchantEntry> ClearAfterPurchase =
        AccessTools.MethodDelegate<Action<MerchantEntry>>(
            AccessTools.DeclaredMethod(typeof(MerchantEntry), "ClearAfterPurchase"));

    [HarmonyPostfix]
    private static void RemoveRandomOffers(MerchantInventory __instance)
    {
        var player = __instance.Player;
        var goldBrick = player.Relics.OfType<MulexGoldBrick>().FirstOrDefault(relic => !relic.IsUsed);
        if (goldBrick == null)
        {
            return;
        }

        // Keep each entry in its original slot so the shop renders it as sold out.
        List<MerchantEntry> offers = [
            .. __instance.CharacterCardEntries,
            .. __instance.ColorlessCardEntries,
            .. __instance.RelicEntries,
            .. __instance.PotionEntries,
            .. __instance.BlitzEntries
        ];
        if (__instance.CardRemovalEntry is { } cardRemoval)
        {
            offers.Add(cardRemoval);
        }

        offers.RemoveAll(entry => !entry.IsStocked);
        for (int removed = 0; removed < MulexGoldBrick.ShopItemsRemoved && offers.Count > 0; removed++)
        {
            int index = player.PlayerRng.Shops.NextInt(offers.Count);
            var entry = offers[index];
            offers.RemoveAt(index);
            switch (entry)
            {
                case MerchantCardRemovalEntry removal:
                    removal.SetUsed();
                    break;
                case BlitzMerchantEntry blitz:
                    blitz.SetUsed();
                    break;
                default:
                    ClearAfterPurchase(entry);
                    break;
            }
        }

        goldBrick.IsUsed = true;
    }
}
