// Included libraries
using System.Runtime.CompilerServices;
using CounterStrikeSharp.API.Core.Capabilities;

// Declare namespace
namespace MOTDManager.Integrations.GameModeManager
{
    // Define class
    // The game mode that's running, for the sections of a page that are only for some modes. From GameModeManager when it's
    // installed, else what css_motd_mode said last. GameModeManager is optional, so its types may not be on the server: only the
    // methods below name them, never a field or a signature, and each is called from a try.
    public class GameModes
    {
        // Define class properties
        public string Named { get; set; } = "";
        private string? _fromGameModeManager;
        private DateTime _readAgain;

        // "" when nothing says. Asked at most once a second: without GameModeManager each try throws
        public string Current
        {
            get
            {
                if (DateTime.UtcNow >= _readAgain)
                {
                    _readAgain = DateTime.UtcNow.AddSeconds(1);
                    try
                    {
                        _fromGameModeManager = FromGameModeManager();
                    }
                    catch (Exception)
                    {
                        _fromGameModeManager = null;
                    }
                }
                return _fromGameModeManager ?? Named;
            }
        }

        // Define class methods
        // Every mode's name, to find mistakes in the pages. Null when they aren't known
        public List<string>? All()
        {
            try
            {
                return AllFromGameModeManager();
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Asked for each time: GameModeManager can be loaded, reloaded or unloaded at any moment
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string? FromGameModeManager()
        {
            return new PluginCapability<global::GameModeManager.Shared.IGameModeApi?>("game_mode:api").Get()?.State.CurrentMode.Name;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static List<string>? AllFromGameModeManager()
        {
            return new PluginCapability<global::GameModeManager.Shared.IGameModeApi?>("game_mode:api").Get()?.State.Modes.Values.Select(mode => mode.Name).ToList();
        }
    }
}
