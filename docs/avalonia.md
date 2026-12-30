# Avalonia

Package: `Rasyidf.Localization.Avalonia`. [Get started](getting-started.md) shows how to add it and the language files.

## Load the languages

In `Program.cs`:

```csharp
using Avalonia;

using Rasyidf.Localization;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
    {
        LocalizationService.Current.Register(typeof(Program).Assembly);
        LocalizationService.Current.Use(null); // the language of the system, or the one from your settings
        return AppBuilder.Configure<App>().UsePlatformDetect();
    }
}
```

It is in `BuildAvaloniaApp` and not in `Main` for the previewer of your editor, which only calls the first. This way it shows texts
instead of keys.

## Texts in XAML

Add the namespace once for each file, then write the key after `l:Tr`:

```xml
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:l="using:Rasyidf.Localization"
        x:Class="MyApp.MainWindow"
        Title="{l:Tr main.title}">
  <StackPanel>
    <Button Content="{l:Tr main.actions.add}" ToolTip.Tip="{l:Tr main.actions.addHint}" />
  </StackPanel>
</Window>
```

It works for any property that takes a text, also attached ones such as `ToolTip.Tip` and `AutomationProperties.Name`.

## Texts with values

`{l:Tr}` takes a key and nothing else. A text with a number or a name in it comes from the view model:

```csharp
public string Status => Tr.Count("main.status.notes", Notes.Count);
```

```xml
<TextBlock Text="{Binding Status}" />
```

Raise `PropertyChanged` for `Status` when the number changes, as for any other property.

## Changing the language

`{l:Tr}` reads the text once, when the window is created. After `Use("de-DE")`, new windows are German, and those that are already
open stay as they are. [Choosing the language](choosing-a-language.md) shows how to offer the choice in your settings.

## Native AOT

Nothing to do. The languages are found by the names of embedded files, and the JSON is read without reflection.
