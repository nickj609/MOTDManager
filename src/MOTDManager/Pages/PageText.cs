// Included libraries
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

// Declare namespace
namespace MOTDManager.Pages
{
    // Define class
    // A page's text: its .md file as the lines addon/motd.xml draws, and who agreed to it
    public static class PageText
    {
        // Define class properties
        public const int MaxLines = 40; // The lines in addon/motd.xml
        public const int MaxParts = 5; // The pieces a line with highlights has there
        public static readonly string[] Icons = { "warning", "shield", "command", "clock", "star", "info", "chat", "people", "trophy", "flag" }; // addon/images/*.png
        private static readonly Regex WithIcon = new(@"^:([a-z]+):\s+", RegexOptions.Compiled);
        private static readonly Regex Command = new(@"^`([^`]+)`\s+(.+)$", RegexOptions.Compiled);
        private static readonly Regex Numbered = new(@"^(\d{1,2}[.)])\s+(.+)$", RegexOptions.Compiled);
        private static readonly Regex ForModes = new(@"\s*\[([^\[\]]+)\]$", RegexOptions.Compiled);
        private static readonly Regex Comment = new(@"<!--.*?-->", RegexOptions.Compiled | RegexOptions.Singleline);
        private static readonly Regex Bold = new(@"(?:\*\*|`)(.+?)(?:\*\*|`)", RegexOptions.Compiled);

        private const string Help = """
            <!-- A page from Pages in MOTDManager.json. Up to 40 lines, read again at every map start or with css_motd_reload.
                 "# " the title, with a line of your own under it: leave out either. "## " a heading, "1. " a rule, "- " a bullet, "> " a note, "! " a red warning, "---" a divider, **text** in color,
                 "- `!rtv` New map" a command.
                 "## Heading [Surf, Bhop]" and what's under it only shows in those game modes.
                 A heading or warning can start with an icon, like "## :clock: Timer": warning, shield, command, clock, star, info, chat, people, trophy, flag. -->

            """;
        public const string DefaultRules = Help + """
            # Server rules

            Play fair, be decent and have fun

            ## :shield: Rules
            1. No cheats, scripts or exploits
            2. Respect everyone: no hate speech or harassment
            3. No mic or chat spam
            4. No griefing or blocking teammates
            5. Admins have the final say

            ! Breaking the rules can get you muted, kicked or banned.

            ## :command: Commands
            - `!motd` Welcome page

            """;
        public const string DefaultMessage = Help + """
            # Welcome

            Thanks for playing here

            ## :command: Commands
            - `!rules` Server rules

            """;

        // What a page's file starts with
        public static string DefaultFor(string file) => file.Equals("rules.md", StringComparison.OrdinalIgnoreCase) ? DefaultRules : DefaultMessage;

        // Define nested classes
        // Kind is a class in addon/motd.css
        public readonly record struct Line(string Kind, string Text, string Number = "", string Icon = "", string More = "");
        // Modes: the game modes it's for, from "## Heading [Surf, Bhop]". Empty: every mode
        public sealed record Section(string[] Modes, List<Line> Lines)
        {
            public bool Shows(string mode) => Modes.Length == 0 || Modes.Contains(mode, StringComparer.OrdinalIgnoreCase);
        }

        public sealed record Page(string Title, string Tagline, List<Section> Sections, string Version)
        {
            public List<Line> LinesFor(string mode) => Sections.Where(section => section.Shows(mode)).SelectMany(section => section.Lines).ToList();
            public bool HasSectionFor(string mode) => Sections.Any(section => section.Modes.Length > 0 && section.Shows(mode));
        }

        // Define class methods
        public static Page Parse(string file)
        {
            string title = "";
            string tagline = "";
            bool underTitle = false;
            bool gap = false;
            List<Line> lines = new();
            List<Section> sections = new() { new(Array.Empty<string>(), lines) };
            foreach (string raw in Comment.Replace(file, "").Split('\n'))
            {
                string text = raw.Trim();
                if (text.Length == 0)
                {
                    gap = true;
                    continue;
                }

                // The first "# " is the title
                if (title.Length == 0 && text.StartsWith("# "))
                {
                    title = Bold.Replace(text[2..].Trim(), "$1");
                    underTitle = true;
                    continue;
                }

                // A plain line right after it goes under it
                if (underTitle)
                {
                    underTitle = false;
                    if (ParseLine(text).Kind == "k-text")
                    {
                        tagline = Bold.Replace(text, "$1");
                        gap = false;
                        continue;
                    }
                }

                // A heading starts a section, and can name the modes it's for
                if (IsHeading(text))
                {
                    Match modes = ForModes.Match(text);
                    if (modes.Success)
                        text = text[..modes.Index];
                    lines = new();
                    sections.Add(new(modes.Success ? modes.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) : Array.Empty<string>(), lines));
                }

                // An empty line only shows between two plain ones: the others have their own space
                Line line = ParseLine(text);
                if (gap && line.Kind == "k-text" && lines.Count > 0 && lines[^1].Kind == "k-text")
                    lines.Add(new("k-gap", ""));

                // A warning right under another is its second line
                if (!gap && line.Kind == "k-warn" && lines.Count > 0 && lines[^1] is { Kind: "k-warn", More: "" })
                    lines[^1] = lines[^1] with { More = Bold.Replace(line.Text, "$1") };
                else
                    lines.Add(line);
                gap = false;
            }

            // What's only for some modes isn't a rule: it doesn't ask everyone again
            return new(title, tagline, sections, Version(sections.Where(section => section.Modes.Length == 0).SelectMany(section => section.Lines)));
        }

        private static bool IsHeading(string text) => text.StartsWith('#') && text.TrimStart('#').StartsWith(' ');

        private static Line ParseLine(string text)
        {
            if (text == "---")
                return new("k-rule", "");
            if (IsHeading(text))
            {
                string icon = TakeIcon(text.TrimStart('#').Trim(), out string heading);
                return new("k-head", Bold.Replace(heading, "$1"), Icon: icon);
            }
            if (text.StartsWith("- ") || text.StartsWith("* "))
            {
                Match command = Command.Match(text[2..].Trim());
                return command.Success ? new("k-cmd", command.Groups[2].Value, command.Groups[1].Value) : new("k-dot", text[2..].Trim());
            }
            if (text.StartsWith("> "))
                return new("k-note", text[2..].Trim());
            if (text.StartsWith("! "))
            {
                string icon = TakeIcon(text[2..].Trim(), out string warning);
                return new("k-warn", warning, Icon: icon.Length > 0 ? icon : "warning");
            }
            Match number = Numbered.Match(text);
            return number.Success ? new("k-num", number.Groups[2].Value, number.Groups[1].Value.TrimEnd('.', ')')) : new("k-text", text);
        }

        // ":clock: Timer" is the clock and "Timer"
        private static string TakeIcon(string text, out string rest)
        {
            Match icon = WithIcon.Match(text);
            rest = icon.Success ? text[icon.Length..] : text;
            return icon.Success ? icon.Groups[1].Value : "";
        }

        // The page's labels can't read tags (the game rejects a layout with html="true"), so a line with **bold** is drawn in pieces:
        // plain, orange, plain, orange, plain. Null without any. A third highlight stays plain
        public static string[]? Parts(string text)
        {
            string[] pieces = Bold.Split(text);
            if (pieces.Length == 1)
                return null;

            string[] parts = new string[MaxParts];
            for (int i = 0; i < MaxParts; i++)
                parts[i] = KeepSpaces(i < MaxParts - 1 ? pieces.ElementAtOrDefault(i) ?? "" : string.Concat(pieces.Skip(i)));
            return parts;
        }

        // A label drops the spaces at its ends, but not no-break ones
        private static string KeepSpaces(string text)
        {
            string trimmed = text.Trim(' ');
            if (trimmed.Length == 0)
                return new string('\u00A0', text.Length);
            int start = text.Length - text.TrimStart(' ').Length;
            int end = text.Length - text.TrimEnd(' ').Length;
            return new string('\u00A0', start) + trimmed + new string('\u00A0', end);
        }

        // Changes when the rules do, so everyone is asked again
        private static string Version(IEnumerable<Line> lines)
        {
            string text = string.Join("\n", lines.Select(line => $"{line.Kind} {line.Number} {line.Text} {line.More}"));
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..12];
        }

        // Closing a page that didn't ask isn't agreeing: with RequireAgree turned on later, they're asked
        public static string Key(string version, bool agree) => agree ? version : version + "-seen";

        // The file has a line per player who agreed: "<SteamID64> <version>"
        public static HashSet<ulong> Agreed(IEnumerable<string> file, string version)
        {
            HashSet<ulong> agreed = new();
            foreach (string line in file)
            {
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (parts.Length == 2 && parts[1] == version && ulong.TryParse(parts[0], out ulong steamId))
                    agreed.Add(steamId);
            }
            return agreed;
        }
    }
}
