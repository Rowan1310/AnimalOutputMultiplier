
namespace AnimalOutputMultiplier;

public class ModConfig
{
    public int Multiplier { get; set; } = 2;

    public bool PreserveQuality { get; set; } = true;

    public bool EnableDebugLogging { get; set; } = false;

    public int GetSafeMultiplier()
    {
        return Multiplier switch
        {
            2 => 2,
            3 => 3,
            5 => 5,
            10 => 10,
            _ => 2
        };
    }
}
