using OSK.Operations.Outputs.Models;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A base class for settings with a specific type of value.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public abstract class Setting<TValue>: Setting, ISetting<TValue>
{
    #region Constructors

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <param name="defaultValue">The default value.</param>
    protected Setting(string name, string? description, string? category, TValue? defaultValue)
        : base(name, description, category)
    {
        DefaultValue = defaultValue;
    }

    #endregion

    #region ISetting

    /// <inheritdoc/>
    public TValue? DefaultValue { get; }

    /// <inheritdoc/>
    public abstract Output Validate(TValue value);

    /// <inheritdoc/>
    public override object? GetDefaultValue()
        => DefaultValue;

    #endregion
}
