using TerreVive.Application;
using TerreVive.Infrastructure;
using Xunit;

namespace TerreVive.Infrastructure.Tests;

public class SaveStoreTests
{
    [Fact]
    public void SlotsAreIndependentAndCorruptSaveDoesNotReplaceCurrentSession()
    {
        var directory = Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        try
        {
            var store = new JsonSaveStore(directory);
            var session = new PrototypeSession(10);
            store.Save("1",session.Capture());
            session.Advance(2,null);
            store.Save("2",session.Capture());
            Assert.Equal(0,PrototypeSession.Restore(store.Load("1")).TickCount);
            Assert.Equal(120,PrototypeSession.Restore(store.Load("2")).TickCount);
            File.WriteAllText(Path.Combine(directory,"1.json"),"{");
            Assert.Throws<InvalidDataException>(()=>store.Load("1"));
            Assert.Equal(120,session.TickCount);
            Assert.Throws<ArgumentException>(()=>store.Save("../escape",session.Capture()));
        }
        finally { if(Directory.Exists(directory)) Directory.Delete(directory,true); }
    }
}
