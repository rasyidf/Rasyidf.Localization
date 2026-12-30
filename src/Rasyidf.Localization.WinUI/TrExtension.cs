using Microsoft.UI.Xaml.Markup;

namespace Rasyidf.Localization.WinUI;

/// <summary>A text in the language of the user, for XAML: {l:Tr Key=common.actions.copy}.</summary>
[MarkupExtensionReturnType(ReturnType = typeof(string))]
public sealed partial class TrExtension : MarkupExtension
{
    /// <summary>The key of the text. WinUI has no short form without the name of the property.</summary>
    public string Key { get; set; } = string.Empty;

    /// <inheritdoc />
    protected override object ProvideValue() => Tr.Get(Key);
}
