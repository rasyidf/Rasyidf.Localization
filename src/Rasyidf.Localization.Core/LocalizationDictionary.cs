using System.Globalization;
using System.Text.Json;

namespace Rasyidf.Localization;

/// <summary>The texts of one language, by keys such as "dialogs.compress.buttons.create".</summary>
/// <param name="culture">The language.</param>
/// <param name="load">Reads the texts, once the first one is needed.</param>
public sealed class LocalizationDictionary(CultureInfo culture, Func<IReadOnlyDictionary<string, string>> load)
{
    private readonly Lazy<IReadOnlyDictionary<string, string>> _texts = new(load);

    /// <summary>The language.</summary>
    public CultureInfo Culture { get; } = culture;

    /// <summary>The texts by key.</summary>
    public IReadOnlyDictionary<string, string> Texts => _texts.Value;

    /// <summary>The language for texts that this one does not have.</summary>
    public LocalizationDictionary? Fallback { get; internal set; }

    /// <summary>The name of the language in itself, for lists where people look for theirs.</summary>
    public string NativeName => Culture.TwoLetterISOLanguageName == "id" ? "Bahasa Indonesia" // The system only says "Indonesia".
        : Culture.Parent.NativeName is { Length: > 0 } name ? Culture.TextInfo.ToUpper(name[0]) + name[1..] : Culture.Name;

    /// <inheritdoc cref="Tr.Get" />
    public string Get(string key, params ReadOnlySpan<object?> values)
    {
        // The key shows what is missing better than an empty label.
        string text = Find(key) ?? Fallback?.Find(key) ?? key;
        return values.IsEmpty ? text : string.Format(CultureInfo.CurrentCulture, text, values);
    }

    /// <inheritdoc cref="Tr.Count" />
    public string Count(string key, long count)
    {
        // Many languages have no form of their own for one.
        string? text = (count == 1 ? Find(key + "_one") : null) ?? Find(key + "_other");
        return text is null && Fallback is not null ? Fallback.Count(key, count) : string.Format(CultureInfo.CurrentCulture, text ?? key, count);
    }

    /// <summary>Reads a JSON file with texts in objects that have the parts of the keys as names.</summary>
    /// <param name="json">The file.</param>
    public static IReadOnlyDictionary<string, string> Read(Stream json)
    {
        var texts = new Dictionary<string, string>();
        using JsonDocument document = JsonDocument.Parse(json);
        Add(document.RootElement, string.Empty);
        return texts;

        void Add(JsonElement parent, string start)
        {
            foreach (JsonProperty property in parent.EnumerateObject())
            {
                if (property.Value.ValueKind == JsonValueKind.Object)
                {
                    Add(property.Value, $"{start}{property.Name}.");
                }
                else
                {
                    texts.Add(start + property.Name, property.Value.GetString()!);
                }
            }
        }
    }

    private string? Find(string key) => Texts.GetValueOrDefault(key);
}