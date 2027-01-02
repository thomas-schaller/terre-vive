namespace TerreVive.Domain;

public sealed class ActorState(bool npc, bool nocturnal)
{
    private double energy = 100;
    public int Health { get; private set; } = 100;
    public int Stamina { get; private set; } = 100;
    public int Energy => (int)Math.Round(energy);
    public Facing Facing { get; internal set; } = Facing.South;
    public bool Sleeping { get; private set; }
    public bool Nocturnal { get; } = nocturnal;
    public bool IsAlive => Health > 0;
    public Inventory Inventory { get; private set; } = new(20);
    public int? ThreatId { get; set; }
    public ActorSnapshot Capture(int id) => new(id,npc,Nocturnal,Health,Stamina,energy,Sleeping,ThreatId,Inventory.Capture(),Facing);
    public static ActorState Restore(ActorSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Health is < 0 or > 100 || snapshot.Stamina is < 0 or > 100 ||
            !double.IsFinite(snapshot.Energy) || snapshot.Energy is < 0 or > 100 ||
            snapshot.Sleeping && (!snapshot.Npc || snapshot.Health == 0) ||
            snapshot.Facing is Facing facing && !Enum.IsDefined(facing))
            throw new ArgumentException("Invalid actor state");
        return new ActorState(snapshot.Npc,snapshot.Nocturnal)
        {
            Health = snapshot.Health, Stamina = snapshot.Stamina, energy = snapshot.Energy,
            Facing = snapshot.Facing ?? Facing.South, Sleeping = snapshot.Sleeping, ThreatId = snapshot.ThreatId, Inventory = Inventory.Restore(snapshot.Inventory)
        };
    }
    public void Damage(int amount) { if (amount > 0) { Health = Math.Max(0, Health - amount); Sleeping = false; } }
    public void Heal(int amount) { if (IsAlive && amount > 0) Health = (int)Math.Min(100L, (long)Health + amount); }
    public bool TrySpend(int amount)
    {
        if (!IsAlive || amount < 0 || amount > Stamina) return false;
        Stamina -= amount; return true;
    }
    public void Recover(int amount) { if (IsAlive && amount > 0) Stamina = (int)Math.Min(100L,(long)Stamina + amount); }
    // Called every ten virtual minutes. Provisional rates: rest ~7.5h from 10%.
    public void UpdateEnergy(bool isDay)
    {
        if (!npc || !IsAlive) return;
        if (Sleeping)
        {
            energy = Math.Min(100,energy + 2);
            if (energy >= 100) Sleeping = false;
        }
        else
        {
            energy = Math.Max(0,energy - (isDay != Nocturnal ? 1 : 2));
            if (energy <= 10) Sleeping = true;
        }
    }
}
