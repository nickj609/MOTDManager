using System.Runtime.CompilerServices;

namespace MOTDManager.Tests.Lang;

// .github/scripts/check-translations.ps1 compares the texts themselves
public class TranslationTests
{
    [Fact]
    public void EveryLanguageHasEveryText()
    {
        string folder = Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "..", "src", "MOTDManager", "lang");
        string[] files = Directory.GetFiles(folder, "*.json");
        Assert.Equal(13, files.Length);
        Assert.All(files, file => Assert.Equal(new[] { "plugin.prefix", "page.agree", "page.ok", "page.chat", "page.mode", "page.countdown" },
            System.Text.Json.JsonDocument.Parse(File.ReadAllText(file)).RootElement.EnumerateObject().Select(text => text.Name)));
    }

    private static string ThisFile([CallerFilePath] string path = "") => path;
}
