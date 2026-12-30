# Language files

These are the files for Avalonia, WinUI 3, Windows Forms and the core. [WPF](wpf.md#language-files) has its own.

## Name

`Strings.{culture}.json`, with the culture as .NET writes it: `en-US`, `de-DE`, `zh-CN`. Capital letters count.

## Content

Objects inside objects, with a text at the end of each branch. The names on the way form the key:

```json
{
  "editor": {
    "actions": {
      "copy": "Copy"
    }
  }
}
```

This text has the key `editor.actions.copy`. The files may only have objects and texts, so no lists and no numbers. JSON also has no
comments.

## Values

`{0}`, `{1}` and so on are places for values:

```json
{ "files": { "moved": "Moved {0} to {1}" } }
```

```csharp
Tr.Get("files.moved", name, folder);
```

A translation may change their order, as in `"{1} contains {0} now"`. These are the
[composite formats](https://learn.microsoft.com/dotnet/standard/base-types/composite-formatting) of .NET, so `{0:N0}` is a number with
separators and `{0:d}` a short date.

If a text with values needs a curly bracket of its own, write the bracket twice.

> Numbers and dates follow the region of the system (`CultureInfo.CurrentCulture`), not the language of the app. Someone in Germany who
> uses your app in English still sees `1.234`. If you want them to match, set `CultureInfo.CurrentCulture` when you choose the language.

## Counting

Give a text two forms, with the endings `_one` and `_other`:

```json
{ "status": { "files_one": "{0:N0} file", "files_other": "{0:N0} files" } }
```

Then ask for the key without the ending:

```csharp
Tr.Count("status.files", 1); // 1 file
Tr.Count("status.files", 0); // 0 files
```

`_one` is only for exactly 1. Languages without a singular, such as Japanese, Chinese and Indonesian, leave it out and only have
`_other`.

Languages with more than two forms, such as Polish, Russian and Arabic, are not fully covered. Word their `_other` so that it fits
every number, for example "Files: {0}".

## What is missing

If a language does not have a key, the English text shows. If English does not have it either, the key itself shows. An app never stops
because of a missing text.

## Good keys

- **Say where the text is and what it does:** `dialogs.export.buttons.start`, not `text17` or `start`.
- **Give each place its own key,** even if the English is the same today. Two buttons with "Open" can need different words elsewhere.
- **Keep shared words in one group,** such as `common.actions.cancel`, but only if they really mean the same everywhere.
- **Do not build sentences from pieces.** `"Delete " + name + "?"` has the wrong order in many languages. Use one text with `{0}`.
- **Write keys out in full in the code.** `Tr.Get("state." + state)` works, but no search and no [test](testing.md) will find it.
