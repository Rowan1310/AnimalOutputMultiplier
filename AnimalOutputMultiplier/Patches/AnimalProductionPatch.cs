
using HarmonyLib;
using StardewValley;
using SObject = StardewValley.Object;

namespace AnimalOutputMultiplier.Patches;

[HarmonyPatch(typeof(FarmAnimal), nameof(FarmAnimal.dayUpdate))]
internal static class AnimalProductionPatch
{
    private static void Prefix(
        FarmAnimal __instance,
        GameLocation environment
    )
    {
        PatchContext.Begin(__instance, environment);

        // Convert pending products into ground drops.
        string? pendingProduce = __instance.currentProduce.Value;

        if (string.IsNullOrWhiteSpace(pendingProduce))
            return;

        try
        {
            string qualifiedId = pendingProduce.StartsWith("(O)")
                ? pendingProduce
                : "(O)" + pendingProduce;

            SObject product =
                ItemRegistry.Create<SObject>(qualifiedId);

            product.Quality = __instance.produceQuality.Value;
            product.CanBeSetDown = false;

            GameLocation target =
                __instance.currentLocation ?? environment;

            if (Utility.spawnObjectAround(
                __instance.Tile,
                product,
                target
            ))
            {
                __instance.currentProduce.Value = null;
            }
        }
        catch (Exception ex)
        {
            ModEntry.Instance.Monitor.Log(
                $"Failed to convert pending animal product: {ex}",
                StardewModdingAPI.LogLevel.Error
            );
        }
    }

    private static void Postfix()
    {
        PatchContext.Complete();
    }

    private static Exception? Finalizer(Exception? __exception)
    {
        PatchContext.Clear();
        return __exception;
    }
}
