using TerreVive.Domain;

namespace TerreVive.Application;

public sealed record PathSnapshot(int Id,Direction[] Directions);
public sealed record MovementSnapshot(int Id,GridPosition From,long Tick,int Duration);
public sealed record MovementDeadline(int Id,long Tick);
public sealed record IntentSnapshot(int Id,NpcIntent Intent);
public sealed record SessionSnapshot(int Version,int NpcCount,int MovementPeriod,int DecisionPeriod,long Tick,
    ulong RandomState,double PendingTicks,bool ManualPause,PrototypeScreen Screen,bool IsRunning,Direction? Input,string Message,
    WorldSnapshot World,GameplaySnapshot Gameplay,CommunitySnapshot[] Communities,PathSnapshot[] Paths,
    MovementSnapshot[] Movements,MovementDeadline[] Deadlines,IntentSnapshot[] Intents);

public interface ISaveStore
{
    bool Exists(string slot);
    void Save(string slot,SessionSnapshot snapshot);
    SessionSnapshot Load(string slot);
}
