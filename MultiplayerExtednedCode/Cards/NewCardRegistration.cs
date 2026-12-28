using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace MultiplayerExtedned.MultiplayerExtednedCode.Cards;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
internal static class NewCardRegistration
{
    [HarmonyPostfix]
    private static void EnsureRegistered()
    {
        ModelDb.Inject(typeof(MulexSplurge));
        ModelDb.Inject(typeof(MulexOverkill));
        ModelDb.Inject(typeof(MulexBloodbath));
        ModelDb.Inject(typeof(MulexFinalBlow));
        ModelDb.Inject(typeof(MulexLudomania));
        ModelDb.Inject(typeof(MulexSplurgePower));
    }
}
