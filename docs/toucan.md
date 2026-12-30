# Translating with Toucan

[Toucan](https://github.com/rasyidf/Toucan) is a free translation editor for Windows, macOS and Linux, by the same author. It shows a
text in all languages together, so a translator never has to open a JSON file.

## Open the files

1. Get Toucan from its [releases](https://github.com/rasyidf/Toucan/releases).
2. Choose **File → Open Folder** and pick the `Locales` folder of your app.
3. Translate, and save. Then build your app again, since the files are part of it.

> Toucan puts the name of the files in front of each key and shows `Strings.main.title`. In your code the key is `main.title`.

## Add a language

Copy `Strings.en-US.json` to a file with the new culture, for example `Strings.fr-FR.json`, and open the folder again. Delete the
texts that you do not translate, rather than leaving them in English. Then Toucan lists them as missing, and the app shows English for
them anyway.

## Check from the command line

From a copy of the Toucan source, this lists what is missing:

```sh
dotnet run --project Toucan.CLI -- check ../MyApp/Locales
```

```text
[Warning] de-DE/Strings.main.actions.add: Missing translation for 'Strings.main.actions.add'
```

A language without a singular gets a warning for each `_one`. You can ignore those.

## Tell translators what they need

- **The key is the context.** `file.status.open` says more than "Open". [Good keys](language-files.md#good-keys) save questions.
- **`{0}` stays in the text,** but may move to where the language needs it.
- **Say how long a text can be** if it has to fit on a small button. German and Indonesian are often longer than English.
