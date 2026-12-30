# Rasyidf.Localization

Show your .NET desktop app in the language of the person who uses it. Texts live in one JSON file for each language, and your windows
ask for them by key:

```xml
<Button Content="{l:Tr editor.actions.copy}" />
```

It finds the best language for each system, falls back to English for what is not translated yet, knows "1 file" from "2 files", and
works with Native AOT.

| Package | For |
| --- | --- |
| `Rasyidf.Localization.Avalonia` | [Avalonia](docs/avalonia.md) |
| `Rasyidf.Localization.WinUI` | [WinUI 3](docs/winui.md) |
| `Rasyidf.Localization.WinForms` | [Windows Forms](docs/winforms.md) |
| `Rasyidf.Localization.Core` | Other .NET apps, and what the three above are built on |
| `Rasyidf.Localization.Wpf` | [WPF](docs/wpf.md), with `Uid` instead of keys. Until 0.5.3 its name was `Rasyidf.Localization` |

They need .NET 10, and are not on NuGet yet. [Get started](docs/getting-started.md) shows how to use them until then.

## Documentation

- [Overview](docs/index.md) and [Get started](docs/getting-started.md)
- [Language files](docs/language-files.md): names, values, counting and good keys
- [Choosing the language](docs/choosing-a-language.md)
- [Testing translations](docs/testing.md), with a test to copy
- [Problems and answers](docs/troubleshooting.md)
- [API](docs/api.md) and [changes](docs/changelog.md)

## Translate with Toucan

[Toucan](https://github.com/rasyidf/Toucan) is a free translation editor for Windows, macOS and Linux. Open the folder with your
language files in it and translate them without touching JSON. [How it works together](docs/toucan.md).

## Build

```sh
dotnet test Rasyidf.Localization.sln
```

[Contributing](docs/CONTRIBUTING.md) has more.

## Authors

* **Rasyid, Muhammad Fahmi** - *Initial work* - [Rasyidf](https://github.com/rasyidf)

See also the list of [contributors](https://github.com/rasyidf/rasyidf.Localization/contributors) who participated in this project.

## License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details

## Acknowledgments

See list of third party components for [additional acknowledgements](https://github.com/rasyidf/rasyidf.Localization/wiki/List-of-Contributors)
