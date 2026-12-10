using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Relics;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class NewRelicRegistration
{
    [HarmonyPostfix]
    private static void EnsureRegistered()
    {
        ModelDb.Inject(typeof(MulexSlinky));
        ModelDb.Inject(typeof(MulexShotgunShell));
        ModelDb.Inject(typeof(MulexRustyEgg));
        ModelDb.Inject(typeof(MulexPliers));
        ModelDb.Inject(typeof(MulexMatchsticks));
        ModelDb.Inject(typeof(MulexAshMortar));
        ModelDb.Inject(typeof(MulexGoldBrick));
        ModelDb.Inject(typeof(MulexCuriousBigBox));
        ModelDb.Inject(typeof(MulexNeowsVengeance));
        ModelDb.Inject(typeof(MulexThreeLeafClover));
        ModelDb.Inject(typeof(MulexBouncy));
        ModelDb.Inject(typeof(MulexReckless));
    }
}

[HarmonyPatch(typeof(EnchantmentModel), nameof(EnchantmentModel.IntendedIconPath), MethodType.Getter)]
internal static class MulexEnchantmentIconPatch
{
    [HarmonyPostfix]
    private static void UseCustomIcon(EnchantmentModel __instance, ref string __result)
    {
        __result = __instance switch
        {
            MulexBouncy => "res://MultiplayerExtedned/images/enchantments/bouncy.png",
            MulexReckless => "res://MultiplayerExtedned/images/enchantments/reckless.png",
            _ => __result
        };
    }
}
