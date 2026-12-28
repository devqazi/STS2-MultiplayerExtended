using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MultiplayerExtedned.MultiplayerExtednedCode.Cards;
using MultiplayerExtedned.MultiplayerExtednedCode.Relics;

namespace MultiplayerExtedned.MultiplayerExtednedCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    private const string ModId = "MultiplayerExtedned";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        ModHelper.AddModelToPool<ColorlessCardPool, MulexSavior>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexHoldTheLine>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexSplinters>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexSilkThreads>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexIncite>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexMisdirection>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexInspire>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexLichsFavor>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexWitchcraft>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexSplurge>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexOverkill>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexBloodbath>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexFinalBlow>();
        ModHelper.AddModelToPool<ColorlessCardPool, MulexLudomania>();
        ModHelper.AddModelToPool<EventCardPool, MulexNeowsWrath>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexFineParchment>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexPinecone>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexGiftbox>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexFeeder>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexCopperLadle>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexWildBerries>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexSlinky>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexShotgunShell>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexRustyEgg>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexPliers>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexMatchsticks>();
        ModHelper.AddModelToPool<SharedRelicPool, MulexAshMortar>();
        ModHelper.AddModelToPool<EventRelicPool, MulexGoldBrick>();
        ModHelper.AddModelToPool<EventRelicPool, MulexCuriousBigBox>();
        ModHelper.AddModelToPool<EventRelicPool, MulexNeowsVengeance>();
        ModHelper.AddModelToPool<EventRelicPool, MulexThreeLeafClover>();
        Harmony harmony = new(ModId);
        harmony.PatchAll();
        Logger.Info("MultiplayerExtedned: Harmony patches applied.");
    }
}
