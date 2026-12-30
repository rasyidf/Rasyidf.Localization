using Avalonia.Markup.Xaml;

namespace Rasyidf.Localization;

/// <summary>A text in the language of the user, for XAML: {l:Tr dialogs.compress.buttons.create}.</summary>
/// <param name="key">The key of the text.</param>
public sealed class TrExtension(string key) : MarkupExtension
{
    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider) => Tr.Get(key);
}