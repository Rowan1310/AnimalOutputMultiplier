
using System;
using System.Linq;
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
        MethodInfo? method = typeof(Utility)
            .GetMethods(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Static
            )
            .FirstOrDefault(method =>
            {
                if (method.Name != "spawnObjectAround")
                    return false;

                ParameterInfo[] parameters = method.GetParameters();

                return parameters.Length >= 3
                    && parameters[0].ParameterType == typeof(Vector2)
                    && parameters[1].ParameterType
                        .IsAssignableFrom(typeof(StardewValley.Object))
                    && parameters[2].ParameterType == typeof(GameLocation);
            });

        if (method == null)
        {
            throw new MissingMethodException(
                "Could not find a compatible Utility.spawnObjectAround method."
            );
        }

        return method;
    }

    private static void Prefix(object[] __args)
    {
        if (PatchContext.ActiveAnimal == null)
            return;

        if (__args.Length < 2)
            return;

        if (__args[1] is StardewValley.Object product)
            PatchContext.Multiply(product);
    }
}

[HarmonyPatch]
internal static class PreventAutoGrabberStoragePatch
{
    private static MethodBase TargetMethod()
    {
        MethodInfo? method = AccessTools.Method(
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
