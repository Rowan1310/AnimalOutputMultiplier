
using HarmonyLib;
using StardewValley;

namespace AnimalOutputMultiplier.Patches;

[HarmonyPatch(typeof(FarmAnimal), "DigUpProduce")]
internal static class TrufflePatch
{
    private static void Prefix(FarmAnimal __instance)
    {
        PatchContext.ActiveAnimal = __instance;
    }

    private static void Postfix()
    {
        PatchContext.ActiveAnimal = null;
    }

    private static Exception? Finalizer(Exception? __exception)
    {
        PatchContext.ActiveAnimal = null;
        return __exception;
    }
}
