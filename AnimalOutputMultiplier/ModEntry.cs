
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace AnimalOutputMultiplier;

public sealed class ModEntry : Mod
{
    internal static ModEntry Instance { get; private set; } = null!;

    internal ModConfig Config { get; private set; } = null!;

    internal int Multiplier => Config.GetSafeMultiplier();

    public override void Entry(IModHelper helper)
    {
        Instance = this;

        Config = helper.ReadConfig<ModConfig>();
        Config.Multiplier = Config.GetSafeMultiplier();
        helper.WriteConfig(Config);

        helper.Events.Content.AssetRequested += OnAssetRequested;

        var harmony = new Harmony(ModManifest.UniqueID);
        harmony.PatchAll(Assembly.GetExecutingAssembly());

        Monitor.Log(
            $"Animal Output Multiplier {Multiplier}x initialized.",
            LogLevel.Info
        );

        Monitor.Log(
            "Animal production and ground-drop patches installed.",
            LogLevel.Info
        );
    }

    private void OnAssetRequested(
        object? sender,
        AssetRequestedEventArgs e
    )
    {
        if (!e.NameWithoutLocale.IsEquivalentTo("Data/FarmAnimals"))
            return;

        e.Edit(
            asset =>
            {
                var animals = asset
                    .AsDictionary<
                        string,
                        StardewValley.GameData.FarmAnimals.FarmAnimalData
                    >()
                    .Data;

                int changed = 0;

                foreach (var entry in animals)
                {
                    var data = entry.Value;

                    if (data.HarvestType
                        != StardewValley.GameData.FarmAnimals.FarmAnimalHarvestType.DropOvernight)
                    {
                        data.HarvestType =
                            StardewValley.GameData.FarmAnimals.FarmAnimalHarvestType.DropOvernight;

                        changed++;
                    }
                }

                Monitor.Log(
                    $"Converted {changed} animal types to DropOvernight.",
                    LogLevel.Debug
                );
            },
            StardewModdingAPI.AssetEditPriority.Late
        );
    }
}
