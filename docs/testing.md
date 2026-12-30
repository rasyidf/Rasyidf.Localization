# Testing translations

A misspelled key does not stop the build, it only looks wrong on the screen. These tests find that and the other common mistakes. They
are for xUnit; copy them into the test project of your app and change the two names at the top.

```csharp
using System.Text.RegularExpressions;

using Rasyidf.Localization;

using Xunit;

public sealed partial class TranslationTests
{
    private static readonly System.Reflection.Assembly App = typeof(MyApp.Program).Assembly;
    private static readonly string Source = Path.Combine(AppContext.BaseDirectory, "../../../../../src/MyApp");

    private readonly LocalizationService _service = new();

    public TranslationTests() => _service.Register(App);

    private LocalizationDictionary English => _service.RegisteredPacks[0];

    [Fact]
    public void Keys_in_the_code_exist()
    {
        string[] missing = [.. Directory.EnumerateFiles(Source, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".cs") || f.EndsWith("xaml"))
            .SelectMany(f => KeyInCode().Matches(File.ReadAllText(f)))
            .Select(m => m.Groups["key"].Value + (m.Value.StartsWith("Tr.Count") ? "_other" : ""))
            .Distinct()
            .Where(k => !English.Texts.ContainsKey(k))];
        Assert.Empty(missing);
    }

    [Fact]
    public void Languages_have_no_unknown_keys() =>
        Assert.All(_service.RegisteredPacks, p => Assert.Empty(p.Texts.Keys.Except(English.Texts.Keys)));

    [Fact]
    public void Translations_have_the_same_values() =>
        Assert.All(_service.RegisteredPacks, p => Assert.All(p.Texts, t => Assert.Equal(Values(English.Texts[t.Key]), Values(t.Value))));

    private static string[] Values(string text) => [.. Value().Matches(text).Select(m => m.Value).Distinct().Order()];

    // Tr.Get("a.b"), Tr.Count("a.b", {l:Tr a.b} and {l:Tr Key=a.b}
    [GeneratedRegex("""(Tr\.(Get|Count)\("|\{l:Tr (Key=)?)(?<key>[\w.]+)""")]
    private static partial Regex KeyInCode();

    [GeneratedRegex(@"\{\d+")]
    private static partial Regex Value();
}
```

| Test | Finds |
| --- | --- |
| `Keys_in_the_code_exist` | A typo in a key, or a text that was never written |
| `Languages_have_no_unknown_keys` | A key that was renamed in English only |
| `Translations_have_the_same_values` | A `{0}` that got lost in translation |

They do not complain about texts that are not translated yet, because the app shows those in English. The first test only sees keys
that are written out, and not the **TextKey** of Windows Forms. For that, add `SetTextKey\(\w+, "` to the expression.

## One language for all other tests

If your tests compare texts, choose the language first. Otherwise they pass or fail depending on the computer:

```csharp
LocalizationService.Current.Use("en-US");
```
