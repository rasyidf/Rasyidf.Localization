# WinUI 3

Package: `Rasyidf.Localization.WinUI`, for Windows 10 1809 and later. [Get started](getting-started.md) shows how to add it and the
language files.

> This package builds, but has not been tried in many apps yet. Please [report](https://github.com/rasyidf/Rasyidf.Localization/issues)
> what does not work.

## Load the languages

In `App.xaml.cs`, before `InitializeComponent`:

```csharp
using Microsoft.UI.Xaml;

using Rasyidf.Localization;

public partial class App : Application
{
    public App()
    {
        LocalizationService.Current.Register(typeof(App).Assembly);
        LocalizationService.Current.Use(null); // the language of the system, or the one from your settings
        InitializeComponent();
    }
}
```

## Texts in XAML

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:l="using:Rasyidf.Localization.WinUI"
        x:Class="MyApp.MainWindow">
  <Button Content="{l:Tr Key=main.actions.add}" />
</Window>
```

Two things differ from Avalonia:

- **`Key=` is required.** WinUI has no markup extensions with a value that has no name.
- **The namespace ends in `WinUI`** in XAML. In C# it is `Rasyidf.Localization`, without the ending.

## Texts with values

These come from code or a view model:

```csharp
public string Status => Tr.Count("main.status.notes", Notes.Count);
```

```xml
<TextBlock Text="{x:Bind ViewModel.Status, Mode=OneWay}" />
```

## Changing the language

`{l:Tr}` reads the text once, when the window is created. Windows that are already open keep their language.
[Choosing the language](choosing-a-language.md) shows how to offer the choice in your settings.

## And .resw files?

WinUI has its own way, with `x:Uid` and `.resw` files, which suits apps that only live on Windows. Keys in JSON make sense when you
share texts with an app for another framework, or want to read a text in C# without a resource loader.
