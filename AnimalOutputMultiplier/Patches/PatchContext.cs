
using System.Collections.Generic;
using System.Linq;
using StardewValley;

namespace AnimalOutputMultiplier.Patches;

internal static class PatchContext
{
    private sealed class ProductionContext
    {
        internal readonly FarmAnimal Animal;
        internal readonly List<GameLocation> Locations;
        internal readonly HashSet<StardewValley.Object> ExistingObjects;
        internal readonly HashSet<StardewValley.Object> ProcessedObjects;

        internal ProductionContext(
            FarmAnimal animal,
            IEnumerable<GameLocation> locations
        )
        {
            Animal = animal;
            Locations = locations.Distinct().ToList();

            ExistingObjects = new HashSet<StardewValley.Object>(
                ReferenceEqualityComparer.Instance
            );

            ProcessedObjects = new HashSet<StardewValley.Object>(
                ReferenceEqualityComparer.Instance
            );

            foreach (GameLocation location in Locations)
            {
                foreach (StardewValley.Object item in location.objects.Values)
                    ExistingObjects.Add(item);
            }
        }
    }

    [ThreadStatic]
    private static ProductionContext? current;

    internal static bool IsActive => current != null;

    internal static void Begin(
        FarmAnimal animal,
        GameLocation environment
    )
    {
        var locations = new List<GameLocation>();

        if (environment != null)
            locations.Add(environment);

        if (animal.currentLocation != null)
            locations.Add(animal.currentLocation);

        GameLocation? indoors = animal.home?.GetIndoors();

        if (indoors != null)
            locations.Add(indoors);

        current = new ProductionContext(animal, locations);
    }

    internal static void Complete()
    {
        ProductionContext? context = current;

        if (context == null)
            return;

        try
        {
            int multiplier = ModEntry.Instance.Multiplier;

            if (multiplier <= 1)
                return;

            foreach (GameLocation location in context.Locations)
            {
                foreach (StardewValley.Object item in location.objects.Values.ToArray())
                {
                    if (context.ExistingObjects.Contains(item))
                        continue;

                    if (!context.ProcessedObjects.Add(item))
                        continue;

                    long newStack = (long)item.Stack * multiplier;

                    item.Stack = (int)Math.Min(
                        int.MaxValue,
                        newStack
                    );

                    if (ModEntry.Instance.Config.EnableDebugLogging)
                    {
                        ModEntry.Instance.Monitor.Log(
                            $"Multiplied {item.QualifiedItemId} to {item.Stack}x.",
                            StardewModdingAPI.LogLevel.Debug
                        );
                    }
                }
            }
        }
        finally
        {
            current = null;
        }
    }

    internal static void Clear()
    {
        current = null;
    }
}
