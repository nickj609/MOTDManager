using System.Reflection;

namespace MOTDManager.Tests.Integrations;

public class GameModesTests
{
    // CounterStrikeSharp looks through the plugin's types to find it: none may need a DLL only GameModeManager brings
    [Fact]
    public void WorksWithoutGameModeManager()
    {
        Assert.False(File.Exists(Path.Combine(AppContext.BaseDirectory, "GameModeManager.Shared.dll")));
        Assert.Contains(typeof(Plugin), typeof(Plugin).Assembly.GetTypes());
        Assert.All(typeof(Plugin).Assembly.GetTypes(), type => type.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance));

        GameModes modes = new();
        Assert.Equal("", modes.Current);
        modes.Named = "Surf";
        Assert.Equal("Surf", modes.Current);
        Assert.Null(modes.All());
    }
}
