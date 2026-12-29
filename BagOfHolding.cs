using System;
using ModernUO.Serialization;

namespace Server.Items;

/// <summary>
/// A bag whose contents weigh less (by default nothing) to whoever or whatever carries it. The bag
/// itself still counts the full weight of what is inside against its own limit.
/// </summary>
[SerializationGenerator(0)]
public partial class BagOfHolding : Bag
{
    // The full weight of the contents. Container keeps its own weight total, but passes the same
    // change on to its parent, so a bag that reports a smaller weight has to keep the real one here.
    private int _contentWeight;

    [Constructible]
    public BagOfHolding() => Hue = 0x48D;

    public override string DefaultName => "a bag of holding";

    public override int DefaultMaxItems => BagOfHoldingSettings.MaxItems;

    // Both limits stay in force in a bank box or a secure container, where a normal bag has none:
    // otherwise a bag could be filled there without limit and carried off for free.
    public override int DefaultMaxWeight => BagOfHoldingSettings.MaxWeight;

    public override int MaxWeight => DefaultMaxWeight;

    // The stock contents line would show the reduced weight; GetProperties adds one with the full weight.
    public override bool DisplaysContent => false;

    [CommandProperty(AccessLevel.GameMaster)]
    public int ContentWeight => _contentWeight;

    /// <summary>What contents of this full weight add to the carrier's load, rounded up.</summary>
    public static int GetCarriedWeight(int fullWeight) =>
        (int)Math.Ceiling(fullWeight * (100 - BagOfHoldingSettings.WeightReduction) / 100.0);

    public override int GetTotal(TotalType type) =>
        type == TotalType.Weight ? GetCarriedWeight(_contentWeight) : base.GetTotal(type);

    public override void UpdateTotal(Item sender, TotalType type, int delta)
    {
        if (type == TotalType.Weight && sender != this && !sender.IsVirtualItem)
        {
            var carried = GetCarriedWeight(_contentWeight);
            _contentWeight += delta;
            delta = GetCarriedWeight(_contentWeight) - carried;

            // The full weight in the tooltip changes even when the carried weight does not.
            InvalidateProperties();
        }

        base.UpdateTotal(sender, type, delta);
    }

    public override void UpdateTotals()
    {
        base.UpdateTotals();
        _contentWeight = base.GetTotal(TotalType.Weight);
    }

    // The running weight can drift from the real one when an item inside changes the weight it reports.
    // Weightless contents would leave that unnoticed, so the bag counts again before it accepts anything.
    private void Recount()
    {
        var fullWeight = _contentWeight;
        var carried = TotalWeight;
        UpdateTotals();

        if (_contentWeight != fullWeight)
        {
            UpdateTotal(this, TotalType.Weight, TotalWeight - carried);
            InvalidateProperties();
        }
    }

    public override bool CheckHold(Mobile m, Item item, bool message, bool checkItems, int plusItems, int plusWeight)
    {
        if (item is BagOfHolding || item is Container container && container.FindItemByType<BagOfHolding>() != null)
        {
            if (message)
            {
                m?.SendMessage("A bag of holding cannot be placed inside another.");
            }

            return false;
        }

        Recount();

        var itemWeight = item.TotalWeight + item.PileWeight;

        if ((m == null || m.AccessLevel < AccessLevel.GameMaster) &&
            _contentWeight + plusWeight + itemWeight > MaxWeight)
        {
            if (message && m != null)
            {
                SendFullWeightMessage(m, item);
            }

            return false;
        }

        // The containers around this one only have to bear the carried weight.
        var carried = GetCarriedWeight(_contentWeight + itemWeight) - GetCarriedWeight(_contentWeight);

        return base.CheckHold(m, item, message, checkItems, plusItems, plusWeight - itemWeight + carried);
    }

    public override void GetProperties(IPropertyList list)
    {
        base.GetProperties(list);

        // Contents: ~1_COUNT~/~2_MAXCOUNT~ items, ~3_WEIGHT~/~4_MAXWEIGHT~ stones
        list.Add(1072241, $"{TotalItems}\t{MaxItems}\t{_contentWeight}\t{MaxWeight}");

        if (BagOfHoldingSettings.WeightReduction > 0)
        {
            list.Add(1072210, BagOfHoldingSettings.WeightReduction); // Weight reduction: ~1_PERCENTAGE~%
        }
    }
}
