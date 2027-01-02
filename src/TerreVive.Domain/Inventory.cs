namespace TerreVive.Domain;

public enum ItemKind { Wood, Stone, Axe, Pickaxe, Sword, Shield, Bandage }
internal readonly record struct PhysicalItem(ItemKind Kind,int Integrity = 100);

public sealed class Inventory(int capacity)
{
    private readonly List<PhysicalItem> items = new();
    public int Capacity { get; } = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
    public int Weight => items.Sum(item => UnitWeight(item.Kind));
    public ItemKind? MainHand { get; private set; }
    public bool ShieldEquipped { get; private set; }
    public int MainIntegrity => MainHand is ItemKind item ? IntegrityOf(item) : 100;
    public int ShieldIntegrity => ShieldEquipped ? IntegrityOf(ItemKind.Shield) : 100;
    private int IntegrityOf(ItemKind item) => items.First(entry => entry.Kind == item).Integrity;
    public int Count(ItemKind item) => items.Count(entry => entry.Kind == item);
    public static int UnitWeight(ItemKind item) => item switch
    {
        ItemKind.Wood => 1, ItemKind.Stone => 2, ItemKind.Axe => 2, ItemKind.Pickaxe => 2,
        ItemKind.Sword => 2, ItemKind.Shield => 3, ItemKind.Bandage => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(item))
    };
    public bool CanAdd(ItemKind item, int amount = 1) =>
        amount > 0 && (long)Weight + (long)UnitWeight(item) * amount <= Capacity;
    public InventorySnapshot Capture() => new(Capacity,items.Select(item=>new ItemSnapshot(item.Kind,item.Integrity)).ToArray(),MainHand,ShieldEquipped);
    public static Inventory Restore(InventorySnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(snapshot.Items);
        var bag = new Inventory(snapshot.Capacity);
        foreach (var item in snapshot.Items)
        {
            if (!Enum.IsDefined(item.Kind) || item.Integrity is < 0 or > 100 || !bag.TryAdd(new PhysicalItem(item.Kind,item.Integrity)))
                throw new ArgumentException("Invalid inventory item or capacity");
        }
        if (snapshot.MainHand is ItemKind hand && (hand == ItemKind.Shield || !bag.TryEquip(hand)))
            throw new ArgumentException("Invalid main hand");
        if (snapshot.ShieldEquipped && !bag.TryEquip(ItemKind.Shield))
            throw new ArgumentException("Missing shield");
        return bag;
    }
    public bool TryAdd(ItemKind item, int amount = 1)
    {
        if (!CanAdd(item,amount)) return false;
        for (int i=0;i<amount;i++) items.Add(new(item));
        return true;
    }
    internal bool TryAdd(PhysicalItem item)
    {
        if (!CanAdd(item.Kind)) return false;
        items.Add(item); return true;
    }
    private int EquippedCount(ItemKind item) => MainHand == item || item == ItemKind.Shield && ShieldEquipped ? 1 : 0;
    public bool TryRemove(ItemKind item, int amount = 1)
    {
        if (amount <= 0 || Count(item) - amount < EquippedCount(item)) return false;
        for (int i=0;i<amount;i++) TryTake(item,out _);
        return true;
    }
    internal bool TryTake(ItemKind item,out PhysicalItem physical)
    {
        physical = default;
        if (Count(item) <= EquippedCount(item)) return false;
        int index = items.FindLastIndex(entry => entry.Kind == item);
        physical = items[index]; items.RemoveAt(index); return true;
    }
    public bool TryEquip(ItemKind item)
    {
        if (Count(item) == 0) return false;
        if (item == ItemKind.Shield) { ShieldEquipped = true; return true; }
        if (item is not (ItemKind.Axe or ItemKind.Pickaxe or ItemKind.Sword)) return false;
        MainHand = item;
        return true;
    }
    public bool TryUnequip() { if (MainHand is null) return false; MainHand = null; return true; }
    public void UnequipShield() => ShieldEquipped = false;
    private void Wear(ItemKind item)
    {
        int index = items.FindIndex(entry => entry.Kind == item);
        if (index >= 0) items[index] = items[index] with { Integrity = Math.Max(0,items[index].Integrity-1) };
    }
    public void WearMain() { if (MainHand is ItemKind item) Wear(item); }
    public void WearShield() { if (ShieldEquipped) Wear(ItemKind.Shield); }
    internal IEnumerable<PhysicalItem> Drain()
    {
        MainHand = null; ShieldEquipped = false;
        var contents = items.ToArray();
        items.Clear();
        return contents;
    }
}
