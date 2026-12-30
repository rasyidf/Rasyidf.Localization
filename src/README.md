# Rasyidf.Localization by key

The library for Avalonia, WinUI 3, Windows Forms and any other .NET app. It is written anew, because the WPF version depends on WPF bindings and on
reflection. It needs no reflection, so it also works in apps that are compiled ahead of time (Native AOT).

- `Rasyidf.Localization.Core` has no user interface. It finds and reads the languages.
- `Rasyidf.Localization.Avalonia` and `Rasyidf.Localization.WinUI` add `{l:Tr}` for XAML.
- `Rasyidf.Localization.WinForms` adds a `TextKey` property to controls and menu items.

These packages are not on NuGet yet.

## Use it

Embed one JSON file for each language. The parts of a key are nested objects, and Toucan can edit the files:

```json
{
  "common": {
    "actions": { "copy": "Copy" },
    "count": { "files_one": "{0:N0} file", "files_other": "{0:N0} files" }
  }
}
```

```xml
<EmbeddedResource Include="Locales/*.json" LogicalName="%(Filename)%(Extension)" WithCulture="false" />
```

Name them `Strings.en-US.json`, `Strings.de-DE.json` and so on. English (`en-US`) must have all texts; what another language
misses shows in English. Choose the language before the first window:

```csharp
LocalizationService.Current.Register(typeof(Program).Assembly);
LocalizationService.Current.Use("de-DE"); // or null for the language of the system
```

Then get texts by key, in C#:

```csharp
Tr.Get("common.actions.copy");
Tr.Count("common.count.files", 3); // files_one or files_other. A language without a singular only needs _other
```

In Avalonia, with `xmlns:l="using:Rasyidf.Localization"`:

```xml
<Button Content="{l:Tr common.actions.copy}" />
```

In WinUI, with `xmlns:l="using:Rasyidf.Localization.WinUI"`:

```xml
<Button Content="{l:Tr Key=common.actions.copy}" />
```

In Windows Forms, drop a `LocalizationProvider` on the form and fill in `TextKey` for each control, or do it in code:

```csharp
var texts = new LocalizationProvider();
texts.SetTextKey(copyButton, "common.actions.copy");
texts.Refresh(); // after another language was chosen
```

## Not taken over from the WPF version

XML files, files with several languages, `Uid` and `Vid`, and changing the language of a window that is already open (only Windows Forms
can, with `Refresh`).

## Build

```sh
dotnet test Rasyidf.Localization.sln
```
