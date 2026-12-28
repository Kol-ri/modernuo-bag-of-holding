using Server.Engines.Craft;

namespace Server.Items;

/// <summary>Adds the bag to the Tailoring menu without a change to ModernUO's DefTailoring.cs.</summary>
public static class BagOfHoldingRecipe
{
    // After DefTailoring.Initialize (default priority 50), which creates the craft system.
    [CallPriority(100)]
    public static void Initialize()
    {
        if (BagOfHoldingSettings.Craftable)
        {
            AddTo(DefTailoring.CraftSystem);
        }
    }

    internal static void AddTo(CraftSystem system)
    {
        var index = system.AddCraft(
            typeof(BagOfHolding),
            1015283, // Miscellaneous
            "bag of holding",
            100.0,
            120.0,
            typeof(Cloth),
            1044286,
            50,
            1044287
        );

        system.AddRes(index, typeof(BarbedLeather), "Barbed Leather", 20, "You do not have enough barbed leather.");
        system.AddRes(index, typeof(Diamond), "Diamond", 10, "You do not have enough diamonds.");
        system.AddRes(index, typeof(GateTravelScroll), "Gate Travel Scroll", 5, "You do not have enough gate travel scrolls.");
    }
}
