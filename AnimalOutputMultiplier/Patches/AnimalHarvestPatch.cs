
using System.Reflection;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Objects;

namespace AnimalOutputMultiplier.Patches;

[HarmonyPatch]
internal static class AnimalHarvestPatch
{
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(Utility),
            "spawnObjectAround",
            new[]
            {
                typeof(Vector2),
                typeof(StardewValley.Object),
                typeof(GameLocation)
            }
        )!;
    }

    private static void Prefix(
        ref StardewValley.Object __1
    )
    {
        if (PatchContext.ActiveAnimal == null)
            return;

        PatchContext.Multiply(__1);
    }
}

[HarmonyPatch]
internal static class PreventAutoGrabberStoragePatch
{
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(Chest),
            "addItem",
            new[] { typeof(Item) }
        )!;
    }

    private static bool Prefix(
        Item item,
        ref Item? __result
    )
    {
        FarmAnimal? animal = PatchContext.ActiveAnimal;

        if (animal == null)
            return true;

        // Only block storage during overnight animal production.
        if (animal.GetHarvestType()
            != StardewValley.GameData.FarmAnimals.FarmAnimalHarvestType.DropOvernight)
        {
            return true;
        }

        // Returning the item as the remainder makes vanilla
        // continue to its ground-drop code.
        __result = item;
        return false;
    }
}
