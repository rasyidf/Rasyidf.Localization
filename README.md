# Rasyidf Localization
![Nuget](https://img.shields.io/nuget/dt/Rasyidf.Localization)

Localization for .NET desktop apps: Avalonia, WinUI 3, Windows Forms and WPF. Texts live in one file for each language, and
[Toucan](https://github.com/rasyidf/Toucan) can edit them.

| Package | For | Texts |
| --- | --- | --- |
| `Rasyidf.Localization.Avalonia` | [Avalonia](#avalonia) | By key: `common.actions.copy` |
| `Rasyidf.Localization.WinUI` | [WinUI 3](#winui-3) | By key |
| `Rasyidf.Localization.WinForms` | [Windows Forms](#windows-forms) | By key |
| `Rasyidf.Localization.Core` | Other .NET apps, and what the three above are built on | By key |
| `Rasyidf.Localization.Wpf` | [WPF](#wpf). Until 0.5.3 its name was `Rasyidf.Localization` | By `Uid` and `Vid` |

An app uses either the WPF package or the others, not both. All of them need .NET 10.

> The packages with these names are not on NuGet yet. Until then, clone this repository beside your app and reference the project:
>
> ```sh
> dotnet add reference ../Rasyidf.Localization/src/Rasyidf.Localization.Avalonia/Rasyidf.Localization.Avalonia.csproj
> ```

## Avalonia, WinUI 3 and Windows Forms

### 1. Add the languages

Make a folder `Locales` with one JSON file for each language: `Strings.en-US.json`, `Strings.de-DE.json` and so on. The parts of a
key are nested objects:

```json
{
  "common": {
    "actions": { "copy": "Copy" },
    "count": { "files_one": "{0:N0} file", "files_other": "{0:N0} files" }
  }
}
```

English (`en-US`) must have all texts. What another language misses shows in English.

Build the files into the app, in its `.csproj`:

```xml
<ItemGroup>
  <EmbeddedResource Include="Locales/*.json" LogicalName="%(Filename)%(Extension)" WithCulture="false" />
</ItemGroup>
```

### 2. Translate them with Toucan

[Toucan](https://github.com/rasyidf/Toucan) is a free translation editor for Windows, macOS and Linux. Choose **File → Open Folder**
and open `Locales`. It shows the languages together and warns about missing texts. Its list has the name of the files in front of each
key, such as `Strings.common.actions.copy`. Leave out `Strings.` in your code. There is more in its
[user guide](https://github.com/rasyidf/Toucan/blob/main/docs/user-guide.md).

### 3. Show the texts

#### Avalonia

Choose the language in `Program.cs`, before the app starts:

```csharp
using Rasyidf.Localization;

public static void Main(string[] args)
{
    LocalizationService.Current.Register(typeof(Program).Assembly);
    LocalizationService.Current.Use(null); // the language of the system, or for example "de-DE"
    BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
}
```

Then use the keys in XAML:

```xml
<Window xmlns:l="using:Rasyidf.Localization">
  <Button Content="{l:Tr common.actions.copy}" />
</Window>
```

#### WinUI 3

Choose the language in `App.xaml.cs`:

```csharp
using Rasyidf.Localization;

public App()
{
    LocalizationService.Current.Register(typeof(App).Assembly);
    LocalizationService.Current.Use(null); // the language of the system, or for example "de-DE"
    InitializeComponent();
}
```

Then use the keys in XAML. WinUI needs the `Key=`, and the namespace ends in `WinUI`:

```xml
<Window xmlns:l="using:Rasyidf.Localization.WinUI">
  <Button Content="{l:Tr Key=common.actions.copy}" />
</Window>
```

#### Windows Forms

Choose the language in `Program.cs`:

```csharp
using Rasyidf.Localization;

[STAThread]
static void Main()
{
    ApplicationConfiguration.Initialize();
    LocalizationService.Current.Register(typeof(Program).Assembly);
    LocalizationService.Current.Use(null); // the language of the system, or for example "de-DE"
    Application.Run(new MainForm());
}
```

Then drop a `LocalizationProvider` on the form in the designer and fill in **TextKey** for each control and menu item. Or do it in
code, after `InitializeComponent()`:

```csharp
using Rasyidf.Localization.WinForms;

var texts = new LocalizationProvider();
texts.SetTextKey(copyButton, "common.actions.copy");
```

After choosing another language, `texts.Refresh()` shows the texts again.

#### In C#, everywhere

```csharp
Tr.Get("common.actions.copy");
Tr.Count("common.count.files", 3); // files_one or files_other. A language without a singular only needs files_other
```

In Avalonia and WinUI, windows that are already open keep their language until they are opened again.

## WPF

### Installation

Version 0.6 needs .NET 10. For .NET Framework 4.8, stay on 0.5.3, which is on NuGet as `Rasyidf.Localization`.

Reference `src/Rasyidf.Localization.Wpf/Rasyidf.Localization.Wpf.csproj` as shown at the top. Then set the folder with the languages
in `App.xaml.cs`:

```csharp
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // set the language packs folder and default language
            LocalizationService.Current.Initialize("Assets", "en-US");
        }
        ...
```

### Usage

Add the namespace in XAML:
``` xml
xmlns:rf="https://rasyidf.github.io/Rasyidf.Localization"
```
All set, now you can implement Binding in any XAML like this:

Bind like this
``` xml 
<MenuItem Header="{rf:Tr File, Uid=11}"/>
```

Or this

``` xml
<TextBlock Text="{rf:Tr Default='Default Hello World', Uid=11}"/>
<TextBlock Text="{rf:Tr FallBackText, Uid=12}"/>
```
Or this, with Format String
``` xml
<TextBlock>
    <Run>
        <rf:Tr Uid="24" Default="Language : {0}, Count : {1} ">
            <Binding FallbackValue="en-US" Mode="OneWay"
                Path="CurrentLanguage" />
            <Binding FallbackValue="0" Mode="OneWay"
                Path="LanguageCount" />
        </rf:Tr>
    </Run>
</TextBlock>
```

in code, you can consume directly by using : 

```csharp
MessageBox.Show(LocalizationService.GetString("511", "Text", "Default Message"),LocalizationService.GetString("511", "Header","Default Title"));
```
another way is to use String extension. `"[uid],[vid]".Localize("[Default]")`

```csharp
MessageBox.Show("511,Text".Localize("Default Message"),("511,Header").Localize("Default Title"));
```

### Language Packs

The Language Pack can be XML or JSON like below, put in the language folder:

> The steps for Toucan above are for the packages with keys, not for these files. Version 0.5 support some additional metadata (AppId, Author, Type, Version) planned for future version.


#### XML Language Pack


```xml
<Pack Version="0.5" AppId="YourAppId" Author="Rasyid" EnglishName="English" CultureName="English" Culture="en-US">
  <Value Id="0" Header="Window Title" />
  <Value Id="11" Header="File" />
  <Value Id="110" Header="Exit"  /> 
  ...
  <Value Id="511" Header="Hello Wold" Text="This Is message String" />
</Pack>
```
 
#### JSON Language Pack

> Version 0.5 Support Json Multilingual Package.

##### Single Language Pack

```json
{   "AppId" : "YourAppId",
    "Version" : "0.5", "Type" : "Single", 
    "EnglishName": "Indonesian", "CultureName": "Bahasa Indonesia",
    "Culture": "id-ID",
    "Data": [ 
    { "Id": 0, "Header": "Judul Jendela" }, 
    { "Id": 11, "Header": "Berkas" }, 
    { "Id": 110, "Header": "Keluar" }
    ]
}
```

##### Multi Language Pack
```json
{
  "AppId": "",
  "Version": "0.5",
  "Type": "Multi",
  "Author": "Rasyid",
  "Languages": [
    {
      "EnglishName": "English", "CultureName": "English", "Culture": "en-US"
    },
    {
      "EnglishName": "German", "CultureName": "Deutsch", "Culture": "de-DE"
    }
  ],

  "Data": [
    {
      "data": [
        {
          "Id": 0,
          "Text": {
            "en-US": "Hello", "de-DE": "Hallo"
          }
        }, 
      ]
    }
    ]
  }
}
```

All Done :)

## What is new

1.0.0-alpha
* New packages with texts by key: Core, Avalonia, WinUI and WinForms.

0.6.0, WPF
* Moved from .NET Framework 4.8 to .NET 10.
* The package and the assembly are now named Rasyidf.Localization.Wpf. Namespaces stay the same.
* Fixed texts with bound values, which always failed, and a bound Uid that did not follow its value.

0.5.3
* Add Localized String - thanks to [SKProCH](https://github.com/SKProCH)
* Fixed Missing Assets location.

0.5.2
* Now rf:Tr will automatically find Uid and Property name based on markup.
* Fixed json stream error when loading metadata. 
* Recreate Demo.WPF because of corrupted file.

0.5.0
* Translation string extension use `"UID, VID".Translate()` to get localized string.
* Multiple Language pack in single file.
* Decouple LanguageStream with Language Item.

0.4.0
* Raw support for xml
* initial json support

## Authors

* **Rasyid, Muhammad Fahmi** - *Initial work* - [Rasyidf](https://github.com/rasyidf)

See also the list of [contributors](https://github.com/rasyidf/rasyidf.Localization/contributors) who participated in this project.

## License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details

## Acknowledgments

See list of third party components for [aditional acknowledgements](https://github.com/rasyidf/rasyidf.Localization/wiki/List-of-Contributors)
