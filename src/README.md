# Rasyidf.Localization by key

The library for Avalonia, WinUI 3, Windows Forms and any other .NET app. It is written anew, because the WPF version depends on WPF bindings and on
reflection. It needs no reflection, so it also works in apps that are compiled ahead of time (Native AOT).

- `Rasyidf.Localization.Core` has no user interface. It finds and reads the languages.
- `Rasyidf.Localization.Avalonia` and `Rasyidf.Localization.WinUI` add `{l:Tr}` for XAML.
- `Rasyidf.Localization.WinForms` adds a `TextKey` property to controls and menu items.

How to use them is in the [documentation](../docs/index.md).

## Not taken over from the WPF version

XML files, files with several languages, `Uid` and `Vid`, and changing the language of a window that is already open (only Windows Forms
can, with `Refresh`).

## Build

```sh
dotnet test Rasyidf.Localization.sln
```
