
using HarmonyLib;
using StardewValley;
using StardewValley.GameData.FarmAnimals;

namespace AnimalOutputMultiplier.Patches;

[HarmonyPatch(typeof(FarmAnimal), "dayUpdate")]
internal static class AnimalProductionPatch
{
    private static void Prefix(FarmAnimal __instance)
    {
        PatchContext.ActiveAnimal = __instance;
    }

    private static void Postfix(
        FarmAnimal __instance,
        GameLocation environment
    )
    {
        // Animals normally harvested with tools are converted
        // into ground drops after their daily production.
        if (__instance.GetHarvestType()
            != FarmAnimalHarvestType.HarvestWithTool)
        {
            return;
        }

        string? produceId = __instance.currentProduce.Value;

        if (string.IsNullOrWhiteSpace(produceId))
            return;

        try
        {
            string qualifiedId = produceId.StartsWith("(O)")
                ? produceId
                : "(O)" + produceId;

            StardewValley.Object product =
                ItemRegistry.Create<StardewValley.Object>(qualifiedId);

            product.Quality = __instance.produceQuality.Value;

            Utility.spawnObjectAround(
                __instance.Tile,
                product,
                environment
            );

            // Clear the pending harvest so it cannot be collected again.
            __instance.currentProduce.Value = null;

            if (ModEntry.Instance.Config.EnableDebugLogging)
            {
                ModEntry.Instance.Monitor.Log(
                    $"Dropped tool-harvest product {qualifiedId} from {__instance.type.Value}.",
                    StardewModdingAPI.LogLevel.Debug
                );
            }
        }
        catch (Exception ex)
        {
            ModEntry.Instance.Monitor.Log(
                $"Failed to drop tool-harvest product: {ex}",
                StardewModdingAPI.LogLevel.Error
            );
        }
    }

    private static Exception? Finalizer(Exception? __exception)
    {
        PatchContext.ActiveAnimal = null;
        return __exception;
    }
}
