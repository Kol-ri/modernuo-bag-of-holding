using System;

namespace Server.Items;

/// <summary>Settings from modernuo.json, read at start-up. See README.md.</summary>
public static class BagOfHoldingSettings
{
    /// <summary>How much lighter the contents are, in percent. 100 makes them weightless.</summary>
    public static int WeightReduction { get; internal set; } = 100;

    /// <summary>The most the contents may really weigh, in stones.</summary>
    public static int MaxWeight { get; internal set; } = 400;

    public static int MaxItems { get; internal set; } = 125;

    public static bool Craftable { get; internal set; } = true;

    public static void Configure()
    {
        WeightReduction = Math.Clamp(ServerConfiguration.GetSetting("bagOfHolding.weightReduction", 100), 0, 100);

        // Zero means "no limit" to the container code, which a weightless bag must never have.
        MaxWeight = Math.Max(1, ServerConfiguration.GetSetting("bagOfHolding.maxWeight", 400));
        MaxItems = Math.Max(1, ServerConfiguration.GetSetting("bagOfHolding.maxItems", 125));

        Craftable = ServerConfiguration.GetSetting("bagOfHolding.craftable", true);
    }
}
