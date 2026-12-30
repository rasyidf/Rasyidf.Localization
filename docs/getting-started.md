# Get started

This is for Avalonia, WinUI 3, Windows Forms and apps that use only the core. For WPF, go to [its own page](wpf.md).

You need the .NET 10 SDK.

## 1. Add the package

The packages are not on NuGet yet. Clone the repository beside your app and reference the project for your framework:

```sh
git clone https://github.com/rasyidf/Rasyidf.Localization.git
cd MyApp
dotnet add reference ../Rasyidf.Localization/src/Rasyidf.Localization.Avalonia/Rasyidf.Localization.Avalonia.csproj
```

For the others, put `WinUI`, `WinForms` or `Core` in place of `Avalonia`, both times.

> The package `Rasyidf.Localization` on NuGet is the old WPF version, not one of these.

## 2. Write the first language

Make a folder `Locales` in your app with a file `Strings.en-US.json`:

```json
{
  "main": {
    "title": "My notes",
    "actions": { "add": "Add a note" },
    "status": { "notes_one": "{0:N0} note", "notes_other": "{0:N0} notes" }
  }
}
```

The name of the file matters: `Strings.`, then the culture, then `.json`. English (`en-US`) is the language that all others fall back
to, so it must be there and have all texts.

## 3. Build the files into the app

Add this to the `.csproj`:

```xml
<ItemGroup>
  <EmbeddedResource Include="Locales/*.json" LogicalName="%(Filename)%(Extension)" WithCulture="false" />
</ItemGroup>
```

Both attributes are needed. Without `LogicalName` the files get a longer name that the library does not look for, and without
`WithCulture="false"` .NET sees the culture in the file name and moves the file into a separate library.

## 4. Load them when the app starts

Do this before you create the first window:

```csharp
using Rasyidf.Localization;

LocalizationService.Current.Register(typeof(Program).Assembly);
LocalizationService.Current.Use(null); // the language of the system
```

The right place for it depends on the framework: [Avalonia](avalonia.md), [WinUI 3](winui.md) or [Windows Forms](winforms.md).

## 5. Show a text

In C#, it is the same everywhere:

```csharp
Tr.Get("main.title");              // My notes
Tr.Count("main.status.notes", 3);  // 3 notes
```

For buttons, menus and titles, use the way of your framework, which is on its page.

## 6. Add a second language

Copy the file to `Strings.de-DE.json` and translate the values, by hand or [with Toucan](toucan.md). Leave the keys as they are:

```json
{
  "main": {
    "title": "Meine Notizen",
    "actions": { "add": "Notiz hinzufügen" },
    "status": { "notes_one": "{0:N0} Notiz", "notes_other": "{0:N0} Notizen" }
  }
}
```

That is all. There is no list of languages to extend, because the app finds the file itself. To try it without changing your system,
write `Use("de-DE")` for a moment.

## If you see keys instead of texts

A label that says `main.title` means that this key was not found in any language, or that the window was created before step 4.
[Problems and answers](troubleshooting.md) goes through the causes.
