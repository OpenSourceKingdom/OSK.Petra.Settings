using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// An on/off setting.
/// </summary>
public class BooleanSetting: Setting<bool>
{
    #region Constructors

    /// <summary>
    /// Creates a setting without a description or category.
    /// </summary>
    public BooleanSetting(string name, bool defaultValue = false)
        : this(name, null, null, defaultValue)
    {
    }

    /// <summary>
    /// Creates a setting without a category.
    /// </summary>
    public BooleanSetting(string name, string? description, bool defaultValue = false) 
        : this (name, description, null, defaultValue)
    {
    }

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <param name="defaultValue">The default value.</param>
    public BooleanSetting(string name, string? description, string? category, bool defaultValue = false)
        : base(name, description, category, defaultValue)
    {
    }

    #endregion

    #region Setting Overrides

    /// <inheritdoc/>
    public override Output Validate(bool value)
        => Out.Success();

    #endregion
}
