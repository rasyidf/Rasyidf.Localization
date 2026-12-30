# Moving from Uid to keys

For apps that used `Rasyidf.Localization` with WPF.

## You stay with WPF

Change the package to `Rasyidf.Localization.Wpf` and your app to .NET 10. Your XAML, C# and language files stay the same, because the
namespaces did not change. [WPF](wpf.md) has the rest.

If you have to stay on .NET Framework 4.8, keep version 0.5.3 of the old package.

## You move the app to Avalonia or WinUI 3

There is no converter for the language files. These are the parts that change:

| WPF | Keys |
| --- | --- |
| `<Value Id="121" Header="Copy" />` | `{ "menu": { "edit": { "copy": "Copy" } } }` |
| `{rf:Tr Copy, Uid=121}` | `{l:Tr menu.edit.copy}`, or with `Key=` in WinUI |
| `"121,Header".Localize("Copy")` | `Tr.Get("menu.edit.copy")` |
| `LocalizationService.Current.Initialize("Assets", "en-US")` | `Register(assembly)`, then `Use("en-US")` |
| Files beside the app, XML or JSON | JSON files inside the app |
| A default text in XAML | The English file |
| `ChangeLanguage` updates open windows | Open windows stay as they are |

One `Uid` with several values, such as `Header` and `Text`, becomes one key for each: `dialogs.hello.title` and `dialogs.hello.text`.

The keys are the real work, and worth some thought. [Good keys](language-files.md#good-keys) has advice.
