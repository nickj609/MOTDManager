// Included libraries
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Extensions;
using CounterStrikeSharp.API.Core.Translations;
using Microsoft.Extensions.Logging;

// Declare namespace
namespace MOTDManager.Pages
{
    // Define class
    // The server's own pages (Pages in the config), like the old MOTD window: one after the other when a player joins and has picked a
    // team (the team screen would cover them), and with their commands. Mouse only: a button closes one. They're
    // addon/motd.xml in the Workshop addon. The server can't tell whether a player has it, and one without it would only
    // have a mouse pointer: so the chat says !agree closes it too. A page with RequireAgree that opened on joining holds them
    // (Agreement.Freeze), and after Agreement.Seconds they're kicked (Agreement.Kick) or it closes. A command never does that.
    public class PageManager
    {
        // Define class dependencies
        private readonly Plugin _plugin;
        private readonly Config _config;
        private readonly GameModes _modes;
        private readonly ILogger _logger;

        // Define class constructor
        public PageManager(Plugin plugin, Config config, GameModes modes)
        {
            _plugin = plugin;
            _config = config;
            _modes = modes;
            _logger = plugin.Logger;
        }

        // Define nested classes
        private sealed class ServerPage(PageSettings settings)
        {
            public readonly PageSettings Settings = settings;
            public PageText.Page Text = PageText.Parse("");
            public HashSet<ulong> Done = new(); // Who agreed to this text, or closed it without RequireAgree
            public CCSCustomHudLayout? Layout;
            public string? LayoutMode; // The mode its text is for. Null: it has to be made again

            public bool MustAgree(CCSPlayerController player) => Settings.RequireAgree && !Done.Contains(player.SteamID);
        }

        // Joined: it opened by itself, so the next one follows. Asked: they have to agree, not only look
        private sealed record OpenPage(ulong SteamId, ServerPage Page, bool Joined, bool Asked, DateTime? Closes);

        // Define class properties
        private string LayoutPath => $"panorama/layout/custom_game/{_config.Layout}.xml";
        private string Mode => _config.ModeSections ? _modes.Current : ""; // "" when it isn't known: only the sections for every mode
        private const string RootId = "motd-root";
        private const string ButtonId = "motd-ok";
        private const int LowTime = 10; // The countdown turns red
        private const float JoinDelay = 1f;      // After the team is picked, so the team screen is gone
        private const float CommandDelay = 0.2f; // Making the page in the same tick as a chat command can drop the player
        private string _agreedFile = "";
        private List<ServerPage> _pages = new();
        private readonly HashSet<(ulong, ServerPage)> _shown = new(); // Since they connected: a map change doesn't show it again
        private readonly HashSet<ulong> _told = new(); // The chat line about the mode's section, once a map
        private readonly Dictionary<int, OpenPage> _open = new(); // By player slot

        // Define on load behavior
        public void Load()
        {
            _agreedFile = Path.Combine(_plugin.ModuleDirectory, "data", "agreed.txt");
            _pages = _config.Pages.Select(settings => new ServerPage(settings)).ToList();
            Read();

            foreach (ServerPage page in _pages)
            {
                foreach (string command in page.Settings.Commands)
                    _plugin.AddCommand($"css_{command}", $"Shows the server's {page.Settings.File} page.", (player, _) => OnPageCommand(player, page));
            }
            _plugin.AddCommand("css_agree", "Agrees to the open page and closes it.", OnAgreeCommand);

            _plugin.RegisterListener<Listeners.OnCustomHudClicked>(OnClick);
            _plugin.RegisterEventHandler<EventPlayerTeam>(OnPlayerTeam);
            _plugin.RegisterEventHandler<EventPlayerConnectFull>(OnPlayerConnectFull);
            _plugin.RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnect);
            _plugin.AddTimer(0.5f, Tick, TimerFlags.REPEAT);
        }

        // Define on map start behavior
        public void OnMapStart()
        {
            // The pages went with the old map. Whoever still had one open sees it again
            foreach (ServerPage page in _pages)
                page.Layout = null;
            foreach (OpenPage open in _open.Values)
                _shown.Remove((open.SteamId, open.Page));
            _open.Clear();

            _told.Clear();
            Read();
            Check();
        }

        // Define class methods
        // The pages' text, and who agreed to it. The first time it makes files to start from
        private void Read()
        {
            // This plugin is in <root>/plugins/<name>: configs is beside plugins
            string root = Path.GetFullPath(Path.Combine(_plugin.ModuleDirectory, "..", ".."));
            foreach (ServerPage page in _pages)
            {
                string file = page.Settings.File;
                try
                {
                    string path = Path.Combine(root, "configs", "plugins", _plugin.ModuleName, file);
                    if (!File.Exists(path))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        File.WriteAllText(path, PageText.DefaultFor(file));
                        _logger.LogInformation("Made {File}: put your own text in it.", path);
                    }

                    page.Text = PageText.Parse(File.ReadAllText(path));
                    page.Done = File.Exists(_agreedFile) ? PageText.Agreed(File.ReadLines(_agreedFile), PageText.Key(page.Text.Version, page.Settings.RequireAgree)) : new();
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    _logger.LogWarning("Can't read {File} or who agreed: {Error}", file, error.Message);
                }
            }
        }

        // css_motd_reload: the files as they are now, also for whoever is reading one (Tick makes a page without a layout again)
        public void Reload()
        {
            Read();
            Check();
            foreach (ServerPage page in _pages)
                page.LayoutMode = null;
        }

        // Called from Plugin.Unload: nobody is left with a page or the mouse pointer
        public void Unload()
        {
            foreach (int slot in _open.Keys.ToList())
                Close(slot);
            foreach (ServerPage page in _pages)
            {
                if (page.Layout is { IsValid: true })
                    page.Layout.Remove();
                page.Layout = null;
            }
        }

        // Mistakes in the files, once a map
        public void Check()
        {
            List<string>? modes = _modes.All();
            foreach (ServerPage page in _pages)
            {
                string file = page.Settings.File;
                foreach (string name in page.Text.Sections.SelectMany(section => section.Modes).Distinct(StringComparer.OrdinalIgnoreCase))
                    if (modes != null && !modes.Contains(name, StringComparer.OrdinalIgnoreCase))
                        _logger.LogWarning("{File} has a section for \"{Mode}\", which isn't one of GameModeManager's modes.", file, name);

                foreach (string icon in page.Text.Sections.SelectMany(section => section.Lines).Select(line => line.Icon).Where(icon => icon.Length > 0 && !PageText.Icons.Contains(icon)).Distinct())
                    _logger.LogWarning("{File} has the icon :{Icon}:, which isn't one of {Icons}.", file, icon, string.Join(", ", PageText.Icons));

                foreach (string name in page.Text.Sections.SelectMany(section => section.Modes).Prepend(""))
                {
                    int count = page.Text.LinesFor(name).Count;
                    if (count <= PageText.MaxLines)
                        continue;
                    _logger.LogWarning("{File} has {Count} lines{Mode}: the page shows the first {Max}.", file, count, name.Length > 0 ? $" in {name}" : "", PageText.MaxLines);
                    break;
                }
            }
        }

        // The next page this player gets without asking
        private ServerPage? NextOnJoin(CCSPlayerController player)
        {
            return _pages.FirstOrDefault(page => page.Settings.Opens(page.Done.Contains(player.SteamID)) && !_shown.Contains((player.SteamID, page)));
        }

        private void OpenNext(CCSPlayerController player)
        {
            if (NextOnJoin(player) is { } page)
                Open(player, page, joined: true);
        }

        private void Open(CCSPlayerController player, ServerPage page, bool joined)
        {
            if (!player.IsValid || player.IsBot)
                return;

            // One they have to agree to stays, with its time: a command doesn't get them out of it
            if (_open.TryGetValue(player.Slot, out OpenPage? open) && open.SteamId == player.SteamID && open.Asked)
            {
                TellToAgree(player);
                return;
            }
            if (!EnsureLayout(page))
                return;

            // Another page of theirs makes way. If that one opened on joining, the rest still follows
            bool follows = joined || open is { Joined: true } && open.SteamId == player.SteamID;
            Close(player.Slot);

            if (joined)
                _shown.Add((player.SteamID, page));
            bool asked = joined && page.MustAgree(player);
            AgreementSettings agreement = _config.Agreement;
            open = new(player.SteamID, page, follows, asked, asked && agreement.Seconds > 0 ? DateTime.UtcNow.AddSeconds(agreement.Seconds) : null);
            _open[player.Slot] = open;
            Hold(player, open);
            Draw(player, open);
            DrawCountdown(player, open);
            if (asked)
                TellToAgree(player);
        }

        private void TellToAgree(CCSPlayerController player)
        {
            using (new WithTemporaryCulture(player.GetLanguage()))
                player.PrintToChat($"{_plugin.Localizer["plugin.prefix"]} {_plugin.Localizer["page.chat"]}");
        }

        // For players who don't get a page: this mode has something on one
        private void TellAboutMode(CCSPlayerController player)
        {
            string mode = Mode;
            if (!_config.ModeMessage || mode.Length == 0)
                return;
            ServerPage? page = _pages.FirstOrDefault(page => page.Settings.Commands.Count > 0 && page.Text.HasSectionFor(mode));
            if (page == null || !_told.Add(player.SteamID))
                return;
            using (new WithTemporaryCulture(player.GetLanguage()))
                player.PrintToChat($"{_plugin.Localizer["plugin.prefix"]} {_plugin.Localizer["page.mode", mode, page.Settings.Commands[0]]}");
        }

        private void Draw(CCSPlayerController player, OpenPage open)
        {
            if (open.Page.Layout is not { IsValid: true } layout)
                return;

            using (new WithTemporaryCulture(player.GetLanguage()))
                layout.SetDialogVariableStringForPlayer(player, RootId, "motd_ok", _plugin.Localizer[open.Page.MustAgree(player) ? "page.agree" : "page.ok"]);
            layout.SetHasClassForPlayer(player, RootId, "is-open", true);
            layout.SetInputCaptureEnabled(player, true);
        }

        private void Close(int slot)
        {
            if (!_open.Remove(slot, out OpenPage? open))
                return;
            CCSPlayerController? player = Utilities.GetPlayerFromSlot(slot);
            Hide(player, open.Page);
            // Not someone who only looked at a page: a paused match can be what holds them
            if (open.Asked && _config.Agreement.Freeze && LivingPawn(player) is { MoveType: MoveType_t.MOVETYPE_OBSOLETE } pawn)
                pawn.Unfreeze();
        }

        private static void Hide(CCSPlayerController? player, ServerPage page)
        {
            if (player == null || !player.IsValid || page.Layout is not { IsValid: true } layout)
                return;
            layout.SetHasClassForPlayer(player, RootId, "is-open", false);
            layout.SetHasClassForPlayer(player, RootId, "has-time", false);
            layout.SetInputCaptureEnabled(player, false);
        }

        // The button, or !agree: remembers it, and shows the next page if they just joined
        private void Finish(CCSPlayerController player)
        {
            if (!_open.TryGetValue(player.Slot, out OpenPage? open) || open.SteamId != player.SteamID)
                return;

            Close(player.Slot);
            if (open.Joined)
                Soon(player, CommandDelay, OpenNext);
            if (!open.Page.Done.Add(player.SteamID))
                return;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_agreedFile)!);
                File.AppendAllText(_agreedFile, $"{player.SteamID} {PageText.Key(open.Page.Text.Version, open.Page.Settings.RequireAgree)}\n");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning("Can't save who agreed, so they're asked again after a restart: {Error}", error.Message);
            }
        }

        private bool LayoutIsCurrent(ServerPage page) => page.Layout is { IsValid: true } && page.LayoutMode == Mode;

        // One layout a page for the server, with each player's own state. The text is the same for everyone
        private bool EnsureLayout(ServerPage page)
        {
            if (LayoutIsCurrent(page))
                return true;

            // The mode's cfg can run after the page was made: it's made again with that mode's sections
            if (page.Layout is { IsValid: true })
            {
                foreach (var (slot, open) in _open)
                    if (open.Page == page)
                        Hide(Utilities.GetPlayerFromSlot(slot), page);
                page.Layout.Remove();
            }
            page.Layout = null;
            CCSCustomHudLayout? layout = Utilities.CreateEntityByName<CCSCustomHudLayout>("custom_hud_layout");
            if (layout == null || layout.Handle == IntPtr.Zero)
            {
                _logger.LogError("The game didn't make the page (custom_hud_layout).");
                return false;
            }
            layout.StrLayout = LayoutPath;
            layout.DispatchSpawn();
            if (!layout.IsValid)
                return false;

            page.LayoutMode = Mode;
            List<PageText.Line> lines = page.Text.LinesFor(page.LayoutMode).Take(PageText.MaxLines).ToList();
            layout.SetDialogVariableString(RootId, "motd_title", page.Text.Title);
            layout.SetDialogVariableString(RootId, "motd_sub", page.Text.Tagline);
            layout.SetHasClass(RootId, "has-title", page.Text.Title.Length > 0);
            layout.SetHasClass(RootId, "has-sub", page.Text.Tagline.Length > 0);
            if (page.Settings.Banner.Length > 0)
            {
                layout.SetHasClass(RootId, "has-banner", true);
                layout.SetHasClass(RootId, $"banner-{page.Settings.Banner}", true);
            }
            layout.SetHasClass(RootId, "is-wide", page.Settings.Width == "wide");
            layout.SetHasClass(RootId, "is-empty", lines.Count == 0);
            if (_config.Accent != "orange")
                layout.SetHasClass(RootId, $"accent-{_config.Accent}", true);
            for (int i = 0; i < lines.Count; i++)
            {
                layout.SetHasClass($"motd-line-{i}", lines[i].Kind, true);
                layout.SetDialogVariableString(RootId, $"motd_t{i}", lines[i].Text);
                layout.SetDialogVariableString(RootId, $"motd_n{i}", lines[i].Number);
                if (PageText.Icons.Contains(lines[i].Icon))
                {
                    layout.SetHasClass($"motd-line-{i}", "has-icon", true);
                    layout.SetHasClass($"motd-line-{i}", $"ico-{lines[i].Icon}", true);
                }
                if (lines[i].More.Length > 0)
                {
                    layout.SetHasClass($"motd-line-{i}", "has-more", true);
                    layout.SetDialogVariableString(RootId, $"motd_m{i}", lines[i].More);
                }
                if (PageText.Parts(lines[i].Text) is not { } parts)
                    continue;
                layout.SetHasClass($"motd-line-{i}", "has-parts", true);
                for (int part = 0; part < parts.Length; part++)
                    layout.SetDialogVariableString(RootId, $"motd_t{i}_{part}", parts[part]);
            }
            page.Layout = layout;
            return true;
        }

        // Until they agree. Again on every tick: a respawn, or the end of a warmup, lets them move
        private void Hold(CCSPlayerController player, OpenPage open)
        {
            if (open.Asked && _config.Agreement.Freeze && LivingPawn(player) is { } pawn && pawn.MoveType != MoveType_t.MOVETYPE_OBSOLETE)
                pawn.Freeze();
        }

        private static CBasePlayerPawn? LivingPawn(CCSPlayerController? player)
        {
            CBasePlayerPawn? pawn = player is { IsValid: true } ? player.Pawn.Value : null;
            return pawn is { IsValid: true } && pawn.LifeState == (byte)LifeState_t.LIFE_ALIVE ? pawn : null;
        }

        // Only when it ends in a kick
        private void DrawCountdown(CCSPlayerController player, OpenPage open)
        {
            if (!_config.Agreement.Kick || open.Closes is not { } closes || open.Page.Layout is not { IsValid: true } layout)
                return;
            int seconds = Math.Max(0, (int)Math.Ceiling((closes - DateTime.UtcNow).TotalSeconds));
            using (new WithTemporaryCulture(player.GetLanguage()))
                layout.SetDialogVariableStringForPlayer(player, RootId, "motd_time", _plugin.Localizer["page.countdown", $"{seconds / 60}:{seconds % 60:00}"]);
            layout.SetHasClassForPlayer(player, RootId, "has-time", true);
            layout.SetHasClassForPlayer(player, RootId, "is-low", seconds <= LowTime);
        }

        private void TimeIsUp(CCSPlayerController player)
        {
            Close(player.Slot);
            if (!_config.Agreement.Kick)
            {
                Soon(player, CommandDelay, OpenNext);
                return;
            }
            if (player.UserId is not int userId)
                return;
            _logger.LogInformation("Kicked {Player} ({SteamId}): they didn't agree in {Seconds} seconds.", player.PlayerName, player.SteamID, _config.Agreement.Seconds);
            Server.ExecuteCommand($"kickid {userId} \"Didn't agree to the server rules\"");
        }

        // A round restart removes the pages: they're made again for those reading, and so does another mode. And pages nobody closed
        private void Tick()
        {
            if (_open.Count == 0)
                return;

            HashSet<ServerPage> redraw = _open.Values.Select(open => open.Page).Distinct().Where(page => !LayoutIsCurrent(page)).ToHashSet();
            foreach (ServerPage page in redraw)
                EnsureLayout(page);

            foreach (var (slot, open) in _open.ToList())
            {
                CCSPlayerController? player = Utilities.GetPlayerFromSlot(slot);
                if (player == null || !player.IsValid || player.SteamID != open.SteamId)
                    _open.Remove(slot);
                else if (open.Closes <= DateTime.UtcNow)
                    TimeIsUp(player);
                else
                {
                    Hold(player, open);
                    if (redraw.Contains(open.Page))
                        Draw(player, open);
                    DrawCountdown(player, open);
                }
            }
        }

        // Define event handlers
        // Their first team since the map started, spectators too
        private HookResult OnPlayerTeam(EventPlayerTeam @event, GameEventInfo info)
        {
            CCSPlayerController? player = @event.Userid;
            if (player == null || !player.IsValid || player.IsBot || @event.Disconnect || @event.Oldteam != 0 || @event.Team == 0)
                return HookResult.Continue;
            Soon(player, JoinDelay, NextOnJoin(player) == null ? TellAboutMode : OpenNext);
            return HookResult.Continue;
        }

        // A page keeps its state by slot, so a new player mustn't get what the last one in it had
        private HookResult OnPlayerConnectFull(EventPlayerConnectFull @event, GameEventInfo info)
        {
            CCSPlayerController? player = @event.Userid;
            if (player != null && player.IsValid && !player.IsBot)
            {
                _open.Remove(player.Slot);
                foreach (ServerPage page in _pages)
                    Hide(player, page);
            }
            return HookResult.Continue;
        }

        private HookResult OnPlayerDisconnect(EventPlayerDisconnect @event, GameEventInfo info)
        {
            CCSPlayerController? player = @event.Userid;
            if (player != null && player.IsValid && !player.IsBot)
            {
                Close(player.Slot);
                ulong steamId = player.SteamID;
                _shown.RemoveWhere(shown => shown.Item1 == steamId);
            }
            return HookResult.Continue;
        }

        private void OnClick(CCSPlayerController player, CCSCustomHudLayout layout, string buttonId)
        {
            if (buttonId != ButtonId || !player.IsValid || !layout.IsValid || !_open.TryGetValue(player.Slot, out OpenPage? open))
                return;
            if (open.Page.Layout is { IsValid: true } own && own.Handle == layout.Handle)
                Finish(player);
        }

        // By slot and SteamID: the player can be gone, and someone else in the slot, by then
        private void Soon(CCSPlayerController player, float delay, Action<CCSPlayerController> action)
        {
            int slot = player.Slot;
            ulong steamId = player.SteamID;
            _plugin.AddTimer(delay, () =>
            {
                CCSPlayerController? current = Utilities.GetPlayerFromSlot(slot);
                if (current != null && current.IsValid && current.SteamID == steamId)
                    action(current);
            }, TimerFlags.STOP_ON_MAPCHANGE);
        }

        // Define command handlers
        private void OnPageCommand(CCSPlayerController? player, ServerPage page)
        {
            if (player == null || !player.IsValid)
                return;

            // Again closes it, for someone who only sees a mouse pointer
            if (_open.TryGetValue(player.Slot, out OpenPage? open) && open.Page == page && !open.Asked)
            {
                if (page.MustAgree(player))
                    Close(player.Slot);
                else
                    Finish(player);
            }
            else
                Soon(player, CommandDelay, current => Open(current, page, joined: false));
        }

        [CommandHelper(whoCanExecute: CommandUsage.CLIENT_ONLY)]
        public void OnAgreeCommand(CCSPlayerController? player, CommandInfo command)
        {
            if (player != null && player.IsValid)
                Finish(player);
        }
    }
}
