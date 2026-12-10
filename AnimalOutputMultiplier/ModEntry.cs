
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;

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

        var harmony = new Harmony(ModManifest.UniqueID);
        harmony.PatchAll(Assembly.GetExecutingAssembly());

        Monitor.Log(
            $"Animal Output Multiplier initialized: {Multiplier}x",
            LogLevel.Info
        );
    }
}
