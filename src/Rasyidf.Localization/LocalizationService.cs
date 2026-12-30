using System.Globalization;
using System.Reflection;

namespace Rasyidf.Localization;

/// <summary>Knows the languages of an app and which one it shows.</summary>
/// <remarks>
/// Choose the language before the first window. Texts that are on the screen, or that the app has kept, do not change afterwards.
/// </remarks>
/// <param name="fallback">The language that has all texts.</param>
public sealed class LocalizationService(string fallback = "en-US")
{
    private readonly List<LocalizationDictionary> _packs = [];

    /// <summary>The service that <see cref="Tr"/> uses.</summary>
    public static LocalizationService Current { get; } = new();

    /// <summary>All languages, the one with all texts first.</summary>
    public IReadOnlyList<LocalizationDictionary> RegisteredPacks => _packs;

    /// <summary>The texts in use.</summary>
    public LocalizationDictionary LanguagePack { get; private set; } =
        new(CultureInfo.InvariantCulture, () => new Dictionary<string, string>());

    /// <summary>
    /// Adds the languages that are built into an app as resources named Strings.{culture}.json, and shows the one with all texts.
    /// </summary>
    /// <param name="assembly">The app.</param>
    public void Register(Assembly assembly)
    {
        const string start = "Strings.";
        const string end = ".json";
        _packs.Clear();
        _packs.AddRange(assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith(start, StringComparison.Ordinal) && n.EndsWith(end, StringComparison.Ordinal))
            .OrderByDescending(n => n == start + fallback + end).ThenBy(n => n, StringComparer.Ordinal)
            .Select(n => new LocalizationDictionary(CultureInfo.GetCultureInfo(n[start.Length..^end.Length]), () =>
            {
                using Stream stream = assembly.GetManifestResourceStream(n)!;
                return LocalizationDictionary.Read(stream);
            })));
        foreach (LocalizationDictionary pack in _packs.Skip(1))
        {
            pack.Fallback = _packs[0];
        }

        LanguagePack = _packs[0];
    }

    /// <summary>Shows a language from now on.</summary>
    /// <param name="code">Its culture, such as "de-DE". If the app does not have it, or it is empty, that of the system is used.</param>
    public void Use(string? code) =>
        LanguagePack = _packs.FirstOrDefault(p => p.Culture.Name == code) ?? Find(CultureInfo.CurrentUICulture);

    /// <summary>Finds the best language for a culture: the same one, or one with the same language and script. Otherwise the first.</summary>
    /// <param name="culture">What the user reads.</param>
    public LocalizationDictionary Find(CultureInfo culture) => _packs.FirstOrDefault(p => p.Culture.Equals(culture))

        // The parent of zh-CN and zh-SG is zh-Hans, but that of zh-TW is zh-Hant, which its readers would not want to mix.
        ?? _packs.FirstOrDefault(p => p.Culture.Parent.Equals(culture) || p.Culture.Parent.Equals(culture.Parent))
        ?? _packs[0];
}