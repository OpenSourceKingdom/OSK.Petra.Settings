namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Describes a setting property and its default value.
/// </summary>
/// <typeparam name="TValue">The type of the property.</typeparam>
public class GameSettingAttribute<TValue>: GameSettingAttribute
{
    #region Variables

    private TValue? _default;

    /// <summary>
    /// The setting's default value.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>When it isn't set, the default is the property's initial value, for example <c>true</c> for <c>public bool VSync { get; set; } = true;</c></item>
    /// </list>
    /// </remarks>
    public TValue? Default
    {
        get => _default;
        set
        {
            _default = value;
            HasDefault = true;
        }
    }

    /// <summary>
    /// Whether <see cref="Default"/> was set.
    /// </summary>
    public bool HasDefault { get; private set; }

    #endregion
}
