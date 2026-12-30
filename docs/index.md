# Rasyidf.Localization

Show your .NET desktop app in the language of the person who uses it. The texts live in one JSON file for each language, outside the
code, and your windows ask for them by key:

```json
{ "editor": { "actions": { "copy": "Kopieren" } } }
```

```xml
<Button Content="{l:Tr editor.actions.copy}" />
```

## Which package

| You build with | Package | How a text gets on the screen |
| --- | --- | --- |
| [Avalonia](avalonia.md) | `Rasyidf.Localization.Avalonia` | `{l:Tr editor.actions.copy}` in XAML |
| [WinUI 3](winui.md) | `Rasyidf.Localization.WinUI` | `{l:Tr Key=editor.actions.copy}` in XAML |
| [Windows Forms](winforms.md) | `Rasyidf.Localization.WinForms` | A **TextKey** property in the designer |
| Something else, such as a console app | `Rasyidf.Localization.Core` | `Tr.Get("editor.actions.copy")` in C# |
| [WPF](wpf.md) | `Rasyidf.Localization.Wpf` | `{rf:Tr Copy, Uid=121}` in XAML |

The first four belong together: they read the same files and share the same C# calls. The WPF package is older and works with numbers
(`Uid`) instead of keys. It can change the language while a window is open. An app uses either WPF or the others, not both.

## Why keys

Many libraries use the English text itself to find a translation. That breaks in two ways:

- **Fixing a typo loses the translations.** The English text was the name of the entry, so every language has to follow.
- **One English word can need two translations.** "Open" on a button is *Öffnen* in German, but as the state of a file it is
  *Geöffnet*. With keys these are two entries, `file.actions.open` and `file.status.open`, and the key tells the translator which one
  it is.

## What it does for you

- **Finds the right language.** Someone with Austrian German gets your German texts. Someone with Traditional Chinese does *not* get
  Simplified Chinese.
- **Falls back to English.** A half-finished translation is still usable, because missing texts show in English.
- **Counts.** "1 file" and "2 files" are two forms of one text. Languages without that difference need only one.
- **Works in small, compiled apps.** The packages with keys use no reflection on your types, so Native AOT and trimming are fine.

## Where to go next

1. [Get started](getting-started.md) takes you from an empty folder to the first translated text.
2. The page of your framework has the details, such as what the designer shows.
3. [Testing translations](testing.md) has a test to copy that finds misspelled keys before your users do.
