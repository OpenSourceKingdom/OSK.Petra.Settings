namespace OSK.Petra.Godot.Settings.Data;

/// <summary>
/// The types of settings a component can be used for.
/// </summary>
public enum SettingType
{
    /// <summary>
    /// An on/off setting.
    /// </summary>
    Boolean,
    /// <summary>
    /// A number setting.
    /// </summary>
    Numeric,
    /// <summary>
    /// A text setting.
    /// </summary>
    String,
    /// <summary>
    /// A setting with a fixed list of choices.
    /// </summary>
    SingleChoice,
}
