# Changes

## 1.0.0-alpha

Core, Avalonia, WinUI and WinForms. Not on NuGet yet.

- New packages with texts by key, from one JSON file for each language.

## 0.6.0

WPF. Not on NuGet yet.

- The package and the assembly are now named `Rasyidf.Localization.Wpf`. Namespaces stay the same.
- It needs .NET 10. For .NET Framework 4.8, stay on 0.5.3.
- Texts with bound values work. They always failed before.
- A bound `Uid` follows its value. It kept the first one before.

## 0.5.3

- Add Localized String - thanks to [SKProCH](https://github.com/SKProCH)
- Fixed Missing Assets location.

## 0.5.2

- Now rf:Tr will automatically find Uid and Property name based on markup.
- Fixed json stream error when loading metadata.
- Recreate Demo.WPF because of corrupted file.

## 0.5.0

- Translation string extension use `"UID, VID".Translate()` to get localized string.
- Multiple Language pack in single file.
- Decouple LanguageStream with Language Item.

## 0.4.0

- Raw support for xml
- initial json support
