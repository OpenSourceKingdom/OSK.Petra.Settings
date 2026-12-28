using OSK.Operations.Outputs.Models;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// Describes a setting with a specific type of value.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public interface ISetting<TValue>: ISetting
{
    /// <summary>
    /// The default value.
    /// </summary>
    TValue? DefaultValue { get; }

    /// <summary>
    /// Checks whether the setting accepts a value.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns>A successful output, or an error that explains what's wrong with the value.</returns>
    Output Validate(TValue value);
}
