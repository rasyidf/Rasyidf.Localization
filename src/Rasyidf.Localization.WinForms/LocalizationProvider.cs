using System.ComponentModel;

namespace Rasyidf.Localization.WinForms;

/// <summary>Gives the controls and menu items of a form a TextKey property. They show the text that has this key.</summary>
/// <remarks>Drop it on a form in the designer, or call <see cref="SetTextKey"/>.</remarks>
[ProvideProperty("TextKey", typeof(Component))]
public sealed class LocalizationProvider : Component, IExtenderProvider, ISupportInitialize
{
    private readonly Dictionary<Component, string> _keys = [];
    private bool _initializing;

    /// <summary>Creates a provider.</summary>
    public LocalizationProvider()
    {
    }

    /// <summary>Creates a provider that goes away with a form. The designer uses this.</summary>
    /// <param name="container">The components of the form.</param>
    public LocalizationProvider(IContainer container) => container.Add(this);

    /// <inheritdoc />
    public bool CanExtend(object extendee) => extendee is Control or ToolStripItem;

    /// <summary>Returns the key of a control or menu item, or an empty text if it has none.</summary>
    /// <param name="target">The control or menu item.</param>
    [DefaultValue("")]
    [Category("Appearance")]
    [Description("The key of the text to show, such as common.actions.copy.")]
    public string GetTextKey(Component target) => _keys.GetValueOrDefault(target, string.Empty);

    /// <summary>Chooses the text of a control or menu item.</summary>
    /// <param name="target">The control or menu item.</param>
    /// <param name="key">The key of the text. An empty one leaves the text as it is from now on.</param>
    public void SetTextKey(Component target, string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            _keys.Remove(target);
            return;
        }

        _keys[target] = key;
        if (!_initializing)
        {
            Show(target, key);
        }
    }

    /// <summary>Shows all texts again, after the app has changed its language.</summary>
    public void Refresh()
    {
        foreach ((Component target, string key) in _keys)
        {
            Show(target, key);
        }
    }

    /// <inheritdoc />
    public void BeginInit() => _initializing = true;

    /// <inheritdoc />
    public void EndInit()
    {
        // The code of the designer can set Text after the key, so the texts wait until it is done.
        _initializing = false;
        Refresh();
    }

    private void Show(Component target, string key)
    {
        if (DesignMode)
        {
            // The designer would save the text as if someone had typed it.
            return;
        }

        switch (target)
        {
            case Control control:
                control.Text = Tr.Get(key);
                break;
            case ToolStripItem item:
                item.Text = Tr.Get(key);
                break;
        }
    }
}
