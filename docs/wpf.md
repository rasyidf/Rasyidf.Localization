# WPF

Package: `Rasyidf.Localization.Wpf`, for .NET 10. It is the original library, which used to be named `Rasyidf.Localization`. Texts have
a number, the `Uid`, and open windows change their language at once.

To see it running, open the solution on Windows and start
[Demo.WPF](https://github.com/rasyidf/Rasyidf.Localization/tree/master/Demo.WPF).

## Set it up

The package is not on NuGet yet. Reference the project from a copy of the repository:

```sh
dotnet add reference ../Rasyidf.Localization/src/Rasyidf.Localization.Wpf/Rasyidf.Localization.Wpf.csproj
```

Put the language files in a folder `Assets`, and copy them beside the app in the `.csproj`:

```xml
<ItemGroup>
  <Content Include="Assets/*" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Load them in `App.xaml.cs`:

```csharp
using System.Windows;

using Rasyidf.Localization;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        LocalizationService.Current.Initialize("Assets", "en-US");
    }
}
```

## Texts in XAML

```xml
<Window xmlns:rf="https://rasyidf.github.io/Rasyidf.Localization">
  <MenuItem Header="{rf:Tr File, Uid=11}" />
</Window>
```

- `File` is the default. It shows if the language does not have the text. With spaces, put it in quotes: `{rf:Tr 'Status bar', Uid=130}`.
- `Uid` says which entry to use.
- Which value of the entry it takes depends on the property, here `Header`. `Vid=Text` chooses another one.

### With values

Put bindings inside, for `{0}`, `{1}` and so on:

```xml
<TextBlock>
  <TextBlock.Text>
    <rf:Tr Uid="24" Default="Language: {0}, count: {1}">
      <Binding Path="CurrentLanguage" />
      <Binding Path="LanguageCount" />
    </rf:Tr>
  </TextBlock.Text>
</TextBlock>
```

If you leave out the `Uid`, the first binding gives it instead, and the text follows when it changes.

## Texts in C\#

```csharp
string title = LocalizationService.GetString("511", "Header", "Default title");
string text = "511,Text".Localize("Default text"); // the same, shorter
```

These return the text once. For a view model that should follow the language, use `LocalizedString` and bind to its `Value`:

```csharp
public LocalizedString Greeting { get; } = new("510", "Content", "Hello");
```

## Change the language

```csharp
LocalizationService.Current.Culture = CultureInfo.GetCultureInfo("de-DE");
```

All windows change at once. `LocalizationService.RegisteredPacks` has the languages that were found, for a list to choose from.

## Language files

Each file is XML or JSON. [Toucan](toucan.md) is for the files of the other packages, not for these.

### XML

```xml
<?xml version="1.0" encoding="utf-8" ?>
<Pack Version="0.5" Author="Rasyid" EnglishName="German" CultureName="Deutsch" Culture="de-DE">
  <Value Id="11" Header="Datei" />
  <Value Id="511" Header="Hallo Welt" Text="Das ist eine Nachricht" />
</Pack>
```

`Culture` is required. The `Id` is the `Uid` in XAML, and all other attributes are values that you name as you like.

### JSON with one language

```json
{
  "Type": "Single",
  "Version": "0.5",
  "EnglishName": "Indonesian",
  "CultureName": "Bahasa Indonesia",
  "Culture": "id-ID",
  "Data": [
    { "Id": 11, "Header": "Berkas" },
    { "Id": 511, "Header": "Halo dunia", "Text": "Ini adalah pesan" }
  ]
}
```

### JSON with several languages

```json
{
  "Type": "Multi",
  "Version": "0.5",
  "Languages": [
    { "EnglishName": "English", "CultureName": "United Kingdom", "Culture": "en-GB" },
    { "EnglishName": "Italian", "CultureName": "Italy", "Culture": "it-IT" }
  ],
  "Data": [
    {
      "data": [
        { "Id": 11, "Header": { "en-GB": "File", "it-IT": "File" } },
        { "Id": 510, "Content": { "en-GB": "Hello", "it-IT": "Ciao" } }
      ]
    }
  ]
}
```

`Type` is required in both. With several languages, each `Id` must be a number, and only the first object in `Data` is read.

If two files have the same culture, the first one wins.
