namespace OSK.Petra.Settings.Options;

/// <summary>
/// Options that decide which values a setting accepts.
/// </summary>
public interface ISettingOptions
{
    /// <summary>
    /// Checks that the options make sense together.
    /// </summary>
    /// <exception cref="System.ArgumentException">The options contradict each other.</exception>
    void Validate();
}
