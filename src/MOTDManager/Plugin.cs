// Included libraries
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Modules.Commands;

// Declare namespace
namespace MOTDManager
{
    // Define class
    [MinimumApiVersion(369)]
    public class Plugin : BasePlugin, IPluginConfig<Config>
    {
        // Define plugin properties
        public override string ModuleName => "MOTDManager";
        public override string ModuleVersion => "1.0.0";
        public override string ModuleAuthor => "Striker-Nick";
        public override string ModuleDescription => "Your server's own pages, like the old MOTD window: a welcome message, the rules, or anything else.";

        // Define class properties
        public Config Config { get; set; } = new();
        private PageManager? _pages;
        private readonly GameModes _modes = new();

        // Define class methods
        public void OnConfigParsed(Config config)
        {
            config.Validate(Logger);
            Config = config;
        }

        public override void Load(bool hotReload)
        {
            _pages = new PageManager(this, Config, _modes);
            _pages.Load();
            RegisterListener<Listeners.OnMapStart>(_ => _pages.OnMapStart());

            AddCommand("css_motd_mode", "Tells MOTDManager the game mode, on servers without GameModeManager: css_motd_mode <name>", OnModeCommand);
            AddCommand("css_motd_reload", "Reads the pages' text again.", OnReloadCommand);
        }

        public override void OnAllPluginsLoaded(bool hotReload)
        {
            _pages?.Check();
        }

        public override void Unload(bool hotReload)
        {
            _pages?.Unload();
        }

        // Define command handlers
        private void OnModeCommand(CCSPlayerController? player, CommandInfo command)
        {
            // The server console or a cfg only
            if (player == null)
                _modes.Named = command.ArgCount > 1 ? command.ArgString.Trim().Trim('"') : "";
        }

        private void OnReloadCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null && !AdminManager.PlayerHasPermissions(player, "@css/root"))
                return;
            _pages?.Reload();
            command.ReplyToCommand("[MOTDManager] The pages' text is up to date.");
        }
    }
}
