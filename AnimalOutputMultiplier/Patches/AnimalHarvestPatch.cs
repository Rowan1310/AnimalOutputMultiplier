
using HarmonyLib;
using StardewValley;
using StardewValley.Objects;

namespace AnimalOutputMultiplier.Patches;

[HarmonyPatch(typeof(Chest), nameof(Chest.addItem))]
internal static class PreventAnimalAutoGrabberStoragePatch
{
    private static bool Prefix(
        Item item,
        ref Item? __result
    )
    {
        if (!PatchContext.IsActive)
            return true;

        // Return the item to vanilla so it can be dropped
        // on the ground instead of being stored in the chest.
        __result = item;

        return false;
    }
}
