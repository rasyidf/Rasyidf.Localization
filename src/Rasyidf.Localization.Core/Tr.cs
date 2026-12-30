namespace Rasyidf.Localization;

/// <summary>Texts in the language of the user.</summary>
public static class Tr
{
    /// <summary>Returns a text.</summary>
    /// <param name="key">Its key, such as "dialogs.compress.buttons.create". Write it out in the call, so that tests can find it.</param>
    /// <param name="values">What to put in place of {0}, {1} and so on.</param>
    public static string Get(string key, params ReadOnlySpan<object?> values) => LocalizationService.Current.LanguagePack.Get(key, values);

    /// <summary>Returns a text with a number of things, in the right form for that number.</summary>
    /// <param name="key">The key without its ending. The files have it with _one and _other, or only _other.</param>
    /// <param name="count">How many, for {0}.</param>
    public static string Count(string key, long count) => LocalizationService.Current.LanguagePack.Count(key, count);
}