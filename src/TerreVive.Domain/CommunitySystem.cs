namespace TerreVive.Domain;

public enum CommunityKind { Village, Camp }
public sealed record FactionView(int Id,int LeaderId);

public sealed class Community
{
    private readonly List<int> members;
    internal Inventory Chest { get; }
    public int Id { get; }
    public int FactionId { get; }
    public CommunityKind Kind { get; }
    public GridPosition Building { get; }
    public IReadOnlyList<int> Members => members.AsReadOnly();
    public int? LeaderId { get; private set; }
    public bool IsActive => LeaderId.HasValue;
    public int Stock(ItemKind kind) => Chest.Count(kind);
    public int StockWeight => Chest.Weight;
    public int StockCapacity => Chest.Capacity;

    internal Community(int id,int factionId,CommunityKind kind,GridPosition building,IEnumerable<int> people,Inventory chest,int? leader)
    {
        Id=id; FactionId=factionId; Kind=kind; Building=building;
        members=people.ToList(); Chest=chest; LeaderId=leader;
    }
    internal void Refresh(World world)
    {
        members.RemoveAll(id=>!world.Characters.ContainsKey(id));
        // Prototype: persuasion has not been implemented; all are tied at zero.
        if (LeaderId is not int leader || !members.Contains(leader))
            LeaderId = members.Count == 0 ? null : members.Min();
    }
    internal CommunitySnapshot Capture() => new(Id,FactionId,Kind,Building,members.ToArray(),LeaderId,Chest.Capture());
}

public sealed class CommunitySystem
{
    private readonly World world;
    private readonly Gameplay gameplay;
    private readonly List<Community> communities = new();
    private readonly Dictionary<int,Community> affiliations = new();
    public CommunitySystem(World world,Gameplay gameplay)
    {
        this.world=world; this.gameplay=gameplay;
        gameplay.ActorDied += _ => Refresh();
    }
    public IReadOnlyList<Community> All => communities.AsReadOnly();
    public IEnumerable<Community> Active => communities.Where(c=>c.IsActive);
    // Faction leadership is a view over the active community leaders, not a second source of stock.
    public IEnumerable<FactionView> Factions => Active.GroupBy(c=>c.FactionId)
        .Select(group=>new FactionView(group.Key,group.Min(c=>c.LeaderId!.Value)));
    public Community? ForActor(int id) => affiliations.GetValueOrDefault(id);
    public Community? AtBuilding(GridPosition position) => communities.FirstOrDefault(c=>c.Building==position);
    public bool TryCreate(int id,int factionId,CommunityKind kind,GridPosition building,IEnumerable<int> inhabitants)
    {
        int[] members = inhabitants.ToArray();
        if (id<=0 || factionId<=0 || !Enum.IsDefined(kind) || communities.Any(c=>c.Id==id) ||
            members.Length==0 || members.Distinct().Count()!=members.Length ||
            members.Any(member=>!world.Characters.ContainsKey(member) || affiliations.ContainsKey(member)) ||
            !world.TryPlaceBuilding(building)) return false;
        var community=new Community(id,factionId,kind,building,members,new Inventory(200),members.Min());
        communities.Add(community);
        foreach (var member in members) affiliations.Add(member,community);
        return true;
    }
    public void Refresh()
    {
        foreach (var community in communities) community.Refresh(world);
        foreach (int id in affiliations.Keys.Where(id=>!world.Characters.ContainsKey(id)).ToArray()) affiliations.Remove(id);
    }
    public bool ShouldDeliver(int id)
    {
        if (ForActor(id) is not { IsActive:true } home || !world.Characters.ContainsKey(id)) return false;
        var bag=gameplay.Actor(id).Inventory;
        int wood=home.Chest.CanAdd(ItemKind.Wood) ? bag.Count(ItemKind.Wood) : 0;
        int stone=home.Chest.CanAdd(ItemKind.Stone) ? bag.Count(ItemKind.Stone) : 0;
        return wood+stone>=3 || wood+stone>0 && (world.IsAdjacent(id,home.Building) || bag.Weight>=bag.Capacity);
    }
    public bool TryDeposit(int id,ItemKind kind)
    {
        if (kind is not (ItemKind.Wood or ItemKind.Stone) ||
            ForActor(id) is not { IsActive:true } home || !world.IsAdjacent(id,home.Building) ||
            !gameplay.CanMove(id) || !home.Chest.CanAdd(kind)) return false;
        var bag=gameplay.Actor(id).Inventory;
        if (!bag.TryTake(kind,out var item)) return false;
        // Capacity checked before transfer; the simulation is single threaded.
        if (!home.Chest.TryAdd(item)) throw new InvalidOperationException("Chest capacity changed during transfer");
        return true;
    }
    public CommunitySnapshot[] Capture()=>communities.Select(c=>c.Capture()).ToArray();
    public static CommunitySystem Restore(World world,Gameplay gameplay,CommunitySnapshot[] snapshots)
    {
        ArgumentNullException.ThrowIfNull(snapshots);
        var system=new CommunitySystem(world,gameplay);
        foreach (var snapshot in snapshots)
        {
            if (snapshot.Id<=0 || snapshot.FactionId<=0 || !Enum.IsDefined(snapshot.Kind) ||
                system.communities.Any(c=>c.Id==snapshot.Id || c.Building==snapshot.Building) || !world.IsBuilding(snapshot.Building) ||
                snapshot.Members.Distinct().Count()!=snapshot.Members.Length ||
                snapshot.Members.Any(id=>!world.Characters.ContainsKey(id) || system.affiliations.ContainsKey(id)) ||
                (snapshot.Members.Length==0 ? snapshot.LeaderId is not null : snapshot.LeaderId is not int leader || !snapshot.Members.Contains(leader)))
                throw new ArgumentException("Invalid community");
            var community=new Community(snapshot.Id,snapshot.FactionId,snapshot.Kind,snapshot.Building,snapshot.Members,
                Inventory.Restore(snapshot.Chest),snapshot.LeaderId);
            system.communities.Add(community);
            foreach (int id in snapshot.Members) system.affiliations.Add(id,community);
        }
        return system;
    }
}
