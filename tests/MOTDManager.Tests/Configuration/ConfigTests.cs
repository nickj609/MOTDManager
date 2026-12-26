using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging.Abstractions;

namespace MOTDManager.Tests.Configuration;

// The settings, and that the docs list the same ones
public class ConfigTests
{
    private static readonly string Repo = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", ".."));
    private static readonly string Wiki = File.ReadAllText(Path.Combine(Repo, "docs", "wiki", "Configuration.md"));

    [Fact]
    public void TheDocsExampleIsWhatTheFirstStartMakes()
    {
        string example = Regex.Match(Wiki, "```json\r?\n(.*?)```", RegexOptions.Singleline).Groups[1].Value;
        using JsonDocument documented = JsonDocument.Parse(example);
        using JsonDocument made = JsonDocument.Parse(JsonSerializer.Serialize(new Config()));
        Assert.Equal(Values(made.RootElement), Values(documented.RootElement));
    }

    [Theory]
    [InlineData(typeof(Config))]
    [InlineData(typeof(AgreementSettings))]
    [InlineData(typeof(PageSettings))]
    public void TheDocsExplainEverySetting(Type settings)
    {
        foreach (string name in settings.GetProperties().Select(property => property.Name).Where(name => name != "Version"))
            Assert.Matches($@"(?m)^\| {name} +\|", Wiki);
    }

    [Fact]
    public void AConfigFromTheDocsReadsBack()
    {
        Config config = JsonSerializer.Deserialize<Config>("""{ "Accent": "blue", "Agreement": { "Kick": true }, "Pages": [ { "File": "info.md", "Commands": [ "info" ] } ], "ConfigVersion": 1 }""")!;
        config.Validate(NullLogger.Instance);

        Assert.Equal("blue", config.Accent);
        Assert.True(config.Agreement.Kick);
        Assert.True(config.Agreement.Freeze); // Left out: as it comes
        PageSettings page = Assert.Single(config.Pages); // Not added to the two it comes with
        Assert.Equal("once", page.ShowOnJoin);
        Assert.Equal("normal", page.Width);
    }

    [Theory]
    [InlineData("!Rules")]
    [InlineData("/rules")]
    [InlineData("css_rules")]
    [InlineData(" rules ")]
    public void CommandsCanBeTypedAnyWay(string typed)
    {
        Config config = new() { Pages = new() { new() { File = "rules.md", Commands = new() { typed } } } };
        config.Validate(NullLogger.Instance);
        Assert.Equal(new[] { "rules" }, config.Pages[0].Commands);
    }

    [Theory]
    [InlineData("../secrets.md")]
    [InlineData("MOTDManager.json")]
    [InlineData("")]
    public void OnlyReadsPagesNextToTheConfig(string file)
    {
        Config config = new() { Pages = new() { new() { File = file } } };
        config.Validate(NullLogger.Instance);
        Assert.Empty(config.Pages);
    }

    [Fact]
    public void ATypoFallsBackToTheDefault()
    {
        Config config = new() { Layout = "../x", Accent = "pink", Pages = new() { new() { File = "a.md", ShowOnJoin = "sometimes", Width = "huge", Banner = "https://x/y.png" } } };
        config.Validate(NullLogger.Instance);
        Assert.Equal(("motd", "orange"), (config.Layout, config.Accent));
        Assert.Equal(("once", "normal", ""), (config.Pages[0].ShowOnJoin, config.Pages[0].Width, config.Pages[0].Banner));
    }

    private static List<string> Values(JsonElement element, string path = "") => element.ValueKind switch
    {
        JsonValueKind.Object => element.EnumerateObject().SelectMany(entry => Values(entry.Value, $"{path}.{entry.Name}")).OrderBy(value => value, StringComparer.Ordinal).ToList(),
        JsonValueKind.Array => element.EnumerateArray().SelectMany((entry, i) => Values(entry, $"{path}[{i}]")).ToList(),
        _ => new() { $"{path}={element.GetRawText()}" }
    };

    private static string ThisFile([CallerFilePath] string path = "") => path;
}
