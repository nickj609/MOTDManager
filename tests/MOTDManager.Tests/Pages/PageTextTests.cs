using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging.Abstractions;

namespace MOTDManager.Tests.Pages;

// The pages' lines, and who agreed to which version of them
public class PageTextTests
{
    [Theory]
    [InlineData("Welcome", "k-text", "Welcome", "")]
    [InlineData("## Rules", "k-head", "Rules", "")]
    [InlineData("## The **rules**", "k-head", "The rules", "")]
    [InlineData("2. No spam", "k-num", "No spam", "2")]
    [InlineData("- A bullet", "k-dot", "A bullet", "")]
    [InlineData("- `!rtv` New map", "k-cmd", "New map", "!rtv")]
    [InlineData("> A note", "k-note", "A note", "")]
    [InlineData("---", "k-rule", "", "")]
    [InlineData("#nospace", "k-text", "#nospace", "")]
    public void ReadsEachKindOfLine(string line, string kind, string text, string number)
    {
        Assert.Equal(new PageText.Line(kind, text, number), Assert.Single(PageText.Parse(line + "\r\n").LinesFor("Casual")));
    }

    [Fact]
    public void ReadsTheTitleAndLeavesOutComments()
    {
        PageText.Page page = PageText.Parse("<!-- a\ncomment -->\n# My **server**\n\nHello\n\nAgain\n\nMore\n\n## Rules\n\n1. One\n");
        Assert.Equal("My server", page.Title);
        Assert.Equal("Hello", page.Tagline);
        Assert.Equal(new[] { "k-text", "k-gap", "k-text", "k-head", "k-num" }, page.LinesFor("Casual").Select(line => line.Kind));
        Assert.Equal("", PageText.Parse("1. One").Title);
    }

    [Fact]
    public void WarningsAndHeadingsHaveIcons()
    {
        List<PageText.Line> lines = PageText.Parse("## :clock: Timer\n## Plain\n! Bad\n! More\n\n! :flag: Other").LinesFor("Surf");
        Assert.Equal(new[] { "clock", "", "warning", "flag" }, lines.Select(line => line.Icon));
        Assert.Equal(new[] { "Timer", "Plain", "Bad", "Other" }, lines.Select(line => line.Text));
        Assert.Equal("More", lines[2].More);
    }

    [Fact]
    public void TheAddonHasEveryIcon()
    {
        string addon = Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "..", "addon");
        string styles = File.ReadAllText(Path.Combine(addon, "motd.css"));
        Assert.All(PageText.Icons, icon =>
        {
            Assert.Contains($".ico-{icon} ", styles);
            Assert.True(File.Exists(Path.Combine(addon, "images", $"{icon}.png")));
        });
    }

    [Fact]
    public void TheAddonHasEveryAccent()
    {
        string styles = File.ReadAllText(Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "..", "addon", "motd.css"));
        Assert.All(Config.Accents.Where(accent => accent != "orange"), accent => Assert.Contains($".accent-{accent} .motd-bar", styles));
        Assert.Contains(new Config().Accent, Config.Accents);
    }

    [Fact]
    public void SectionsCanBeForSomeModes()
    {
        const string rules = "1. No spam\n## Timer [surf, Kreedz Climbing]\n- **!r** restart\n## Commands\n- **!game** menu\n";
        PageText.Page page = PageText.Parse(rules);

        Assert.Equal(new[] { "No spam", "Commands", "**!game** menu" }, page.LinesFor("Casual").Select(line => line.Text));
        Assert.Equal(new[] { "No spam", "Timer", "**!r** restart", "Commands", "**!game** menu" }, page.LinesFor("Surf").Select(line => line.Text));
        Assert.True(page.HasSectionFor("Kreedz Climbing"));
        Assert.False(page.HasSectionFor("Casual"));

        // Only the rest asks everyone again
        Assert.Equal(page.Version, PageText.Parse(rules.Replace("restart", "start again")).Version);
        Assert.NotEqual(page.Version, PageText.Parse(rules.Replace("menu", "all commands")).Version);
    }

    [Theory]
    [InlineData("rules.md", "Server rules", 9)]
    [InlineData("motd.md", "Welcome", 2)]
    public void TheFilesItMakesAreRight(string file, string title, int lines)
    {
        PageText.Page page = PageText.Parse(PageText.DefaultFor(file));
        Assert.Equal(title, page.Title);
        Assert.NotEqual("", page.Tagline);
        Assert.Equal(lines, page.LinesFor("Casual").Count);
    }

    [Fact]
    public void LeavesOutPagesAndCommandsThatCantWork()
    {
        Config pages = new()
        {
            Accent = " Blue ",
            Pages = new()
            {
                new() { File = "motd.md", Commands = new() { "!MOTD", "css_welcome", "agree", "motd_reload", "two words" }, ShowOnJoin = "Always", Width = " Wide ", Banner = "My-Banner" },
                new() { File = "MOTD.md" },
                new() { File = "MOTDManager.json" },
                new() { File = "../rules.md" },
                new() { File = "rules.md", Commands = new() { "rules", "motd" }, ShowOnJoin = "sometimes", Width = "huge", Banner = "../x.png" }
            }
        };
        pages.Validate(NullLogger.Instance);

        Assert.Equal(new[] { "motd.md", "rules.md" }, pages.Pages.Select(page => page.File));
        Assert.Equal(new[] { "motd", "welcome" }, pages.Pages[0].Commands);
        Assert.Equal(new[] { "rules" }, pages.Pages[1].Commands);
        Assert.Equal(new[] { "always", "once" }, pages.Pages.Select(page => page.ShowOnJoin));
        Assert.Equal("blue", pages.Accent);
        Assert.Equal(new[] { ("wide", "my-banner"), ("normal", "") }, pages.Pages.Select(page => (page.Width, page.Banner)));
    }

    [Fact]
    public void TheNewSettingsAreFineAsTheyCome()
    {
        Config pages = new();
        pages.Validate(NullLogger.Instance);
        Assert.Equal(new[] { "motd", "rules" }, pages.Pages.SelectMany(page => page.Commands));
    }

    [Fact]
    public void DrawsHighlightsInPieces()
    {
        Assert.Null(PageText.Parts("No highlight"));
        Assert.Equal(new[] { "Type\u00A0", "!rtv", "\u00A0now", "", "" }, PageText.Parts("Type **!rtv** now"));
        Assert.Equal(new[] { "", "a", "\u00A0", "b", "\u00A0c\u00A0" }, PageText.Parts("**a** **b** **c** "));
    }

    // The game rejects the whole page for anything else (CustomHudLayout in Valve's point_script.d.ts)
    [Fact]
    public void ThePageOnlyHasWhatTheGameAllows()
    {
        var allowed = new Dictionary<string, string[]>
        {
            ["Panel"] = new[] { "id", "class", "hittest" },
            ["Label"] = new[] { "id", "class", "hittest", "text" },
            ["Image"] = new[] { "id", "class", "hittest", "src" },
            ["Button"] = new[] { "id", "class" }
        };
        string path = Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "..", "addon", "motd.xml");
        foreach (var element in System.Xml.Linq.XDocument.Load(path).Root!.Elements().Where(e => e.Name != "styles").SelectMany(e => e.DescendantsAndSelf()))
            Assert.All(element.Attributes(), a => Assert.Contains(a.Name.LocalName, allowed[element.Name.LocalName]));
    }

    [Fact]
    public void ThePageHasThatManyLines()
    {
        string layout = File.ReadAllText(Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "..", "addon", "motd.xml"));
        Assert.Contains($"\"motd-line-{PageText.MaxLines - 1}\"", layout);
        Assert.DoesNotContain($"\"motd-line-{PageText.MaxLines}\"", layout);
    }

    [Fact]
    public void NewRulesAskEveryoneAgain()
    {
        string before = PageText.Parse("1. No spam").Version;
        string after = PageText.Parse("1. No spam\n2. No cheats").Version;
        string[] file = { $"76561198000000001 {before}", $"76561198000000002 {after}", "", "not a line" };

        Assert.Equal(new[] { 76561198000000001UL }, PageText.Agreed(file, before));
        Assert.Equal(new[] { 76561198000000002UL }, PageText.Agreed(file, after));
    }

    [Fact]
    public void ClosingAMessageIsntAgreeing()
    {
        string version = PageText.Parse("1. No spam").Version;
        string[] file = { $"76561198000000001 {PageText.Key(version, false)}", $"76561198000000002 {PageText.Key(version, true)}" };

        Assert.Equal(new[] { 76561198000000002UL }, PageText.Agreed(file, PageText.Key(version, true)));
        Assert.Equal(new[] { 76561198000000001UL }, PageText.Agreed(file, PageText.Key(version, false)));
        Assert.Equal(version, PageText.Key(version, true));
    }

    [Theory]
    [InlineData("once", false, true)]
    [InlineData("once", true, false)]
    [InlineData("always", true, true)]
    [InlineData("never", false, false)]
    public void ShowsOnJoinAsSet(string showOnJoin, bool done, bool shows)
    {
        Assert.Equal(shows, new PageSettings { ShowOnJoin = showOnJoin }.Opens(done));
    }

    private static string ThisFile([CallerFilePath] string path = "") => path;
}
