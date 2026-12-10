
using StardewValley;

namespace AnimalOutputMultiplier.Patches;

internal static class PatchContext
{
    [ThreadStatic]
    private static FarmAnimal? activeAnimal;

    internal static FarmAnimal? ActiveAnimal
    {
        get => activeAnimal;
        set => activeAnimal = value;
    }

    internal static void Multiply(StardewValley.Object item)
    {
        if (activeAnimal == null || item == null)
            return;

        int multiplier = ModEntry.Instance.Multiplier;

        if (multiplier > 1)
            item.Stack *= multiplier;
    }
}
