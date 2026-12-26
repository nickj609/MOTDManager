// Included libraries
using System.Text.Json.Serialization;
using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Logging;

// Declare namespace
namespace MOTDManager
{
    // Define class
    public class Config : BasePluginConfig
    {
        [JsonPropertyName("ConfigVersion")]
        public override int Version { get; set; } = 1; // Higher when a setting is removed or changes its meaning: the release notes then say so
        public string Layout { get; set; } = "motd"; // The page's layout in the Workshop addon: panorama/layout/custom_game/<Layout>.xml. Another name for your own addon beside one that has "motd" already
        public string Accent { get; set; } = "orange"; // The side bars, headings and rule numbers: "orange", "red", "blue", "green", "purple" or "white"
        public bool ModeSections { get; set; } = true; // "## Heading [Surf, Bhop]" and what's under it only shows in those game modes, from GameModeManager or css_motd_mode. false = never shows
        public bool ModeMessage { get; set; } = true; // Players who don't get a page on joining see a chat line when a page has something for this mode, once a map
        public AgreementSettings Agreement { get; set; } = new(); // For pages with RequireAgree
        public List<PageSettings> Pages { get; set; } = new()
        {
            new() { File = "motd.md", Commands = new() { "motd" }, ShowOnJoin = "always" },
            new() { File = "rules.md", Commands = new() { "rules" }, ShowOnJoin = "never" }
        };

        public static readonly string[] Accents = { "orange", "red", "blue", "green", "purple", "white" }; // addon/motd.css has a class for each but orange

        // Mistakes are put right or left out, so the rest still works
        public void Validate(ILogger logger)
        {
            Layout = Layout.Trim().ToLowerInvariant();
            if (Layout.Length == 0 || !IsName(Layout))
            {
                logger.LogWarning("Layout \"{Value}\" isn't a name of letters, numbers, _ and -: using \"motd\".", Layout);
                Layout = "motd";
            }
            Accent = Accent.Trim().ToLowerInvariant();
            if (!Accents.Contains(Accent))
            {
                logger.LogWarning("Accent \"{Value}\" isn't one of {Accents}: using \"orange\".", Accent, string.Join(", ", Accents));
                Accent = "orange";
            }

            HashSet<string> files = new(StringComparer.OrdinalIgnoreCase);
            HashSet<string> commands = new() { "agree", "motd_mode", "motd_reload" };
            List<PageSettings> pages = new();
            foreach (PageSettings page in Pages)
            {
                // Next to MOTDManager.json, and never one of the other files there
                page.File = page.File.Trim();
                if (page.File != Path.GetFileName(page.File) || !page.File.EndsWith(".md", StringComparison.OrdinalIgnoreCase) || !files.Add(page.File))
                {
                    logger.LogWarning("\"{File}\" is left out. Each page needs its own .md file, without a folder.", page.File);
                    continue;
                }

                page.ShowOnJoin = page.ShowOnJoin.Trim().ToLowerInvariant();
                if (page.ShowOnJoin is not ("once" or "always" or "never"))
                {
                    logger.LogWarning("{File} has ShowOnJoin \"{Value}\", which isn't \"once\", \"always\" or \"never\": using \"once\".", page.File, page.ShowOnJoin);
                    page.ShowOnJoin = "once";
                }

                page.Width = page.Width.Trim().ToLowerInvariant();
                if (page.Width is not ("normal" or "wide"))
                {
                    logger.LogWarning("{File} has Width \"{Value}\", which isn't \"normal\" or \"wide\": using \"normal\".", page.File, page.Width);
                    page.Width = "normal";
                }
                page.Banner = page.Banner.Trim().ToLowerInvariant();
                if (!IsName(page.Banner))
                {
                    logger.LogWarning("{File} has Banner \"{Value}\". It's a name, like \"default\", not a file or a link: using none.", page.File, page.Banner);
                    page.Banner = "";
                }

                List<string> own = new();
                foreach (string typed in page.Commands)
                {
                    string command = typed.Trim().TrimStart('!', '/').ToLowerInvariant();
                    if (command.StartsWith("css_"))
                        command = command[4..];
                    if (command.Length > 0 && command.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') && commands.Add(command))
                        own.Add(command);
                    else
                        logger.LogWarning("{File} can't have the command \"{Command}\". It's taken, or has more than letters, numbers and _.", page.File, typed);
                }
                page.Commands = own;
                pages.Add(page);
            }
            Pages = pages;
        }

        private static bool IsName(string text) => text.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-');
    }

    // Until a player agrees to a page that opened when they joined
    public class AgreementSettings
    {
        public bool Freeze { get; set; } = true; // They can't move
        public int Seconds { get; set; } = 60; // Time to agree, with a countdown when Kick is on. 0 = no limit
        public bool Kick { get; set; } = false; // Out of time: true = kicked, false = the page closes and they're asked again next time. A player whose addon didn't load only sees a mouse pointer, and has to type !agree
    }

    public class PageSettings
    {
        public string File { get; set; } = ""; // Its text, next to this file
        public List<string> Commands { get; set; } = new(); // What opens it in chat, without the "!"
        public string ShowOnJoin { get; set; } = "once"; // "once" = until they agree or close it, and again when the text changes, "always" = every time they connect, "never" = only with its command
        public bool RequireAgree { get; set; } = false; // true = an "I agree" button, and Agreement counts when it opens on joining. false = "OK"
        public string Width { get; set; } = "normal"; // "normal" or "wide"
        public string Banner { get; set; } = ""; // The picture on top, by its name in the Workshop addon: "default", or one you built into your own copy. Empty: none

        public bool Opens(bool done) => ShowOnJoin switch
        {
            "always" => true,
            "never" => false,
            _ => !done
        };
    }

}
