
using System.Reflection;
using HarmonyLib;
using StardewValley;
using StardewValley.Objects;

namespace AnimalOutputMultiplier.Patches;

[HarmonyPatch]
internal static class PreventAutoGrabberStoragePatch
{
    private static MethodBase TargetMethod()
    {
        MethodBase? method = AccessTools.Method(
            typeof(Chest),
            "addItem",
            new[] { typeof(Item) }
        );

        if (method == null)
        {
            throw new MissingMethodException(
                "Could not find Chest.addItem(Item)."
            );
        }

        return method;
    }

    private static bool Prefix(
        Item item,
        ref Item? __result
    )
    {
        FarmAnimal? animal = PatchContext.ActiveAnimal;

        if (animal == null)
            return true;

        if (animal.GetHarvestType()
            != StardewValley.GameData.FarmAnimals.FarmAnimalHarvestType.DropOvernight)
        {
            return true;
        }

        __result = item;
        return false;
    }
}
