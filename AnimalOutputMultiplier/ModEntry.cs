
using StardewModdingAPI;

namespace AnimalOutputMultiplier;

public sealed class ModEntry : Mod
{
    internal static ModEntry Instance { get; private set; } = null!;

    internal ModConfig Config { get; private set; } = null!;

    public override void Entry(IModHelper helper)
    {
        Instance = this;

        Config = helper.ReadConfig<ModConfig>();

        Config.Multiplier = Config.GetSafeMultiplier();

        helper.WriteConfig(Config);

        Monitor.Log(
            $"Animal Output Multiplier initialized. Multiplier: {Config.Multiplier}x",
            LogLevel.Info
        );
    }
}
