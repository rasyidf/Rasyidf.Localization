using System.Globalization;

namespace Rasyidf.Localization.Tests;

/// <summary>Finding a language, and its texts.</summary>
public sealed class LocalizationTests
{
    private readonly LocalizationService _service = new();

    /// <summary>Loads the languages of this project.</summary>
    public LocalizationTests() => _service.Register(typeof(LocalizationTests).Assembly);

    [Theory]
    [InlineData("de-DE", "de-DE")]
    [InlineData("de-AT", "de-DE")]
    [InlineData("de", "de-DE")]
    [InlineData("zh-SG", "zh-CN")]
    [InlineData("zh-TW", "en-US")]
    [InlineData("fr-FR", "en-US")]
    public void Finds_the_best_language(string culture, string expected) =>
        Assert.Equal(expected, _service.Find(CultureInfo.GetCultureInfo(culture)).Culture.Name);

    [Fact]
    public void Texts_follow_the_language_and_fall_back_to_English()
    {
        Assert.Equal("Copy", _service.LanguagePack.Get("actions.copy"));
        _service.Use("de-DE");
        Assert.Equal("Kopieren", _service.LanguagePack.Get("actions.copy"));
        Assert.Equal("Paste", _service.LanguagePack.Get("actions.paste"));
        Assert.Equal("a nach b verschoben", _service.LanguagePack.Get("moved", "a", "b"));
        Assert.Equal("not.there", _service.LanguagePack.Get("not.there"));
    }

    [Theory]
    [InlineData("en-US", "1 file", "2 files")]
    [InlineData("de-DE", "1 Datei", "2 Dateien")]
    [InlineData("zh-CN", "1 个文件", "2 个文件")]
    public void Counts_use_the_right_form(string culture, string one, string two)
    {
        _service.Use(culture);
        Assert.Equal([one, two], new[] { 1, 2 }.Select(n => _service.LanguagePack.Count("files", n)));
    }

    [Fact]
    public void The_extension_uses_the_current_language()
    {
        LocalizationService.Current.Register(typeof(LocalizationTests).Assembly);
        LocalizationService.Current.Use("de-DE");
        Assert.Equal("Kopieren", new TrExtension("actions.copy").ProvideValue(null!));
    }
}
