namespace TerreVive.Domain;

// Persistence data only: no graphics, external clock or framework-specific serializer.
public sealed record ItemSnapshot(ItemKind Kind,int Integrity);
public sealed record InventorySnapshot(int Capacity,ItemSnapshot[] Items,ItemKind? MainHand,bool ShieldEquipped);
public sealed record ActorSnapshot(int Id,bool Npc,bool Nocturnal,int Health,int Stamina,double Energy,bool Sleeping,int? ThreatId,InventorySnapshot Inventory,Facing? Facing = null);
public sealed record TerrainCellSnapshot(GridPosition Position,TerrainType Type);
public sealed record TerrainSnapshot(TerrainGenerationSettings Settings,ulong RandomState,TerrainCellSnapshot[] Cells);
public sealed record CharacterLocation(int Id,GridPosition Position);
public sealed record GroundSnapshot(GridPosition Position,ItemSnapshot[] Items);
public sealed record WorldSnapshot(int Width,int Height,int ExplorationRadius,GridPosition LastPlayerPosition,
    TerrainSnapshot? Terrain,GridPosition[] Obstacles,GridPosition[] Buildings,CharacterLocation[] Characters,GroundSnapshot[] Ground);
public sealed record ActivitySnapshot(int Id,ActorActivity Type,GridPosition Target,long Impact,long End,ItemKind? Item,bool Resolved);
public sealed record GameplaySnapshot(ActorSnapshot[] Actors,ActivitySnapshot[] Activities,CharacterLocation[] Guards);
public sealed record CommunitySnapshot(int Id,int FactionId,CommunityKind Kind,GridPosition Building,int[] Members,int? LeaderId,InventorySnapshot Chest);
