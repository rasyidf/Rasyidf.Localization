# API

The namespace is `Rasyidf.Localization` unless it says otherwise. For the classes of the WPF package, see [WPF](wpf.md).

## Tr

The class for everyday use. It uses the language that `LocalizationService.Current` shows.

| Member | What it does |
| --- | --- |
| `Get(string key, params values)` | Returns a text, with the values in place of `{0}`, `{1}` and so on |
| `Count(string key, long count)` | Returns the form for a number, from `key_one` or `key_other`. `{0}` is the number |

## LocalizationService

| Member | What it does |
| --- | --- |
| `Current` | The one that `Tr` uses |
| `Register(Assembly assembly)` | Finds all `Strings.{culture}.json` in an app and shows English. Calling it again starts over, so all languages must be in one assembly |
| `Use(string? code)` | Shows a language. Without a code, or with one that the app does not have, it takes that of the system |
| `Find(CultureInfo culture)` | Returns the [best match](choosing-a-language.md#follow-the-system) for a culture, without showing it |
| `RegisteredPacks` | All languages, English first |
| `LanguagePack` | The language in use |

`new LocalizationService("id-ID")` makes one that falls back to another language than English. It is of use in tests and tools, but
`Tr` and the XAML extensions always use `Current`.

## LocalizationDictionary

One language.

| Member | What it does |
| --- | --- |
| `Culture` | Its culture |
| `NativeName` | Its name in itself, such as "Deutsch" |
| `Texts` | All texts by key, without those of the fallback |
| `Fallback` | The language for missing texts, or `null` for the first one |
| `Get`, `Count` | As in `Tr`, for this language |
| `Read(Stream json)` | Reads a language file into keys and texts |

## TrExtension

For XAML, written as `{l:Tr}`.

| Framework | Namespace | Use |
| --- | --- | --- |
| Avalonia | `Rasyidf.Localization` | `{l:Tr main.title}` |
| WinUI 3 | `Rasyidf.Localization.WinUI` | `{l:Tr Key=main.title}` |

## LocalizationProvider

For Windows Forms, in `Rasyidf.Localization.WinForms`.

| Member | What it does |
| --- | --- |
| `SetTextKey(Component target, string key)` | Shows the text of a key on a control or menu item. An empty key ends that and leaves the text |
| `GetTextKey(Component target)` | Returns the key, or an empty text |
| `Refresh()` | Shows all texts again, after the language changed |

## Threads

Load the languages and choose one on the thread that starts the app. After that, `Tr` can be used from any thread.
