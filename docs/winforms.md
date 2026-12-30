# Windows Forms

Package: `Rasyidf.Localization.WinForms`. [Get started](getting-started.md) shows how to add it and the language files.

> This package builds, but has not been tried in many apps yet. Please [report](https://github.com/rasyidf/Rasyidf.Localization/issues)
> what does not work.

## Load the languages

In `Program.cs`, before the first form:

```csharp
using Rasyidf.Localization;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        LocalizationService.Current.Register(typeof(Program).Assembly);
        LocalizationService.Current.Use(null); // the language of the system, or the one from your settings
        Application.Run(new MainForm());
    }
}
```

## Texts in the designer

1. Build the project once, so the designer knows the new component.
2. Drag a **LocalizationProvider** from the toolbox onto the form. It appears below it, like a `ToolTip` or a `Timer`.
3. Select a button, label or menu item and fill in **TextKey**, under *Appearance*.

The designer keeps showing the text you typed in **Text**. That is on purpose: otherwise it would save the translated text into your
form. The text for the key appears when the app runs.

## Texts in code

```csharp
using Rasyidf.Localization.WinForms;

public partial class MainForm : Form
{
    private readonly LocalizationProvider _texts = new();

    public MainForm()
    {
        InitializeComponent();
        _texts.SetTextKey(this, "main.title");
        _texts.SetTextKey(addButton, "main.actions.add");
    }
}
```

`SetTextKey` takes controls, forms and the items of menus, toolbars and status bars.

## Texts with values

```csharp
statusLabel.Text = Tr.Count("main.status.notes", notes.Count);
```

Do not give such a label a **TextKey** as well, or the two overwrite each other.

## Changing the language

A form can follow at once:

```csharp
LocalizationService.Current.Use("de-DE");
_texts.Refresh();
```

`Refresh` sets the texts of everything with a key on that form. Texts with values are yours to set again.
