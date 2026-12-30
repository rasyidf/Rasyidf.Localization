# Contributing

Bug reports, translations of the demo and pull requests are welcome. For anything larger than a fix, please open an
[issue](https://github.com/rasyidf/Rasyidf.Localization/issues) first, so nobody works on something that does not fit. Everyone follows
the [code of conduct](CODE_OF_CONDUCT.md).

## Build and test

You need the .NET 10 SDK. Everything builds on Windows, macOS and Linux:

```sh
dotnet test Rasyidf.Localization.sln
```

The WPF, WinUI and Windows Forms parts only *run* on Windows. The tests for WPF use stand-ins for its classes, so they run everywhere.

| Folder | Content |
| --- | --- |
| `src` | One project for each package |
| `tests/Rasyidf.Localization.Tests` | Tests for the core and Avalonia |
| `tests/Rasyidf.Localization.Wpf.Tests` | Tests for WPF |
| `Demo.WPF` | A small WPF app with six languages |
| `docs` | These pages |

## Before a pull request

1. Add a test for what you fix or add.
2. Describe the change in `docs/changelog.md`.
3. If it changes how the library is used, change the page about it too.

## These pages

They are Markdown, built with [MkDocs](https://www.mkdocs.org). To see them as you write:

```sh
uv run --no-project --with-requirements docs/requirements.txt mkdocs serve
```
