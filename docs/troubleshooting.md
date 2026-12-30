# Problems and answers

## A label shows its key

The key was not found, not even in English. Check these in order:

1. **Is it spelled the same in `Strings.en-US.json`?** Capital letters count.
2. **Did you ask for a counted text with `Tr.Get`?** A text with `_one` and `_other` needs `Tr.Count`.
3. **Was the window created before `Register`?** Load the languages first.
4. **Is it only in the previewer?** See [Avalonia](avalonia.md#load-the-languages).

## Everything is in English

- If `Use` gets a code such as `"de"`, it does not match `"de-DE"` and the language of the system is used.
- If a window was open already, it keeps its language. See [When it takes effect](choosing-a-language.md#when-it-takes-effect).
- If the build made a folder such as `de-DE` beside your app, `WithCulture="false"` is missing in the
  [project file](getting-started.md#3-build-the-files-into-the-app).

## The app stops in Register

`ArgumentOutOfRangeException` means that no language was found. Either the files are not built in, or they have other names. This shows
what is there:

```csharp
Console.WriteLine(string.Join("\n", typeof(Program).Assembly.GetManifestResourceNames()));
```

You should see `Strings.en-US.json`, with nothing in front. If there is more, `LogicalName` is missing.

## The app stops at the first text

A file is read when its first text is needed, so mistakes in it show then:

- `JsonException`: it is not valid JSON. Often it is a comma after the last entry, or a comment.
- `InvalidOperationException`: a value is a number, `true` or a list. All values must be texts.
- `ArgumentException`: the same key is there twice.
- `FormatException`: a text has a `{` that is not a value, or asks for more values than the code gives.

## The names clash

`LocalizationService` and `Tr` exist in the WPF package and in the core, in the same namespace. An app can only use one of them.
