# Choosing the language

For Avalonia, WinUI 3, Windows Forms and the core. In [WPF](wpf.md#change-the-language) this works differently.

## Follow the system

```csharp
LocalizationService.Current.Use(null);
```

It looks for the best match for `CultureInfo.CurrentUICulture`:

| The system has | Your app has | It shows |
| --- | --- | --- |
| `de-DE` | `en-US`, `de-DE` | `de-DE`, the same culture |
| `de-AT` | `en-US`, `de-DE` | `de-DE`, the same language |
| `zh-SG` | `en-US`, `zh-CN` | `zh-CN`, since both use simplified characters |
| `zh-TW` | `en-US`, `zh-CN` | `en-US`, since its readers use traditional characters |
| `fr-FR` | `en-US`, `de-DE` | `en-US`, as there is no French |

## Let people choose

`RegisteredPacks` has all languages of the app, English first and the rest by code. `NativeName` is the name of each in itself, so
people find theirs even if they cannot read the current one:

```csharp
foreach (LocalizationDictionary language in LocalizationService.Current.RegisteredPacks)
{
    Console.WriteLine($"{language.NativeName} ({language.Culture.Name})"); // Deutsch (de-DE)
}
```

Add an entry such as "Same as the system" at the top, and save it as an empty text. Then one line at the start covers both cases:

```csharp
LocalizationService.Current.Use(settings.Language); // "de-DE", or empty for the system
```

If the saved language is no longer in the app, `Use` also takes that of the system. It wants the full code: `"de"` is not `"de-DE"`.

## When it takes effect

| | Windows that are open | New windows |
| --- | --- | --- |
| Avalonia, WinUI 3 | Stay as they are | New language |
| Windows Forms | New language after `Refresh()` | New language |

In Avalonia and WinUI, the simplest way is to say "Restart the app to change the language everywhere" beside the list. It avoids a
window that is half in one language and half in another.
