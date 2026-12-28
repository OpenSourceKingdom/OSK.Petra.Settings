using OSK.Operations.Outputs.Models;
using System;
using System.Reflection;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// Holds the current value of a setting.
/// </summary>
public interface ISettingHandle
{
    /// <summary>
    /// Raised with the new value whenever the value changes, including when changes are undone or reset.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The value isn't applied or saved yet, so this can be used to preview it.</item>
    /// </list>
    /// </remarks>
    event Action<object?>? OnSettingChanged;

    /// <summary>
    /// The setting the value is for.
    /// </summary>
    ISetting Setting { get; }

    /// <summary>
    /// The property on the settings class that the setting is for.
    /// </summary>
    PropertyInfo Property { get; }

    /// <summary>
    /// The name to show, which is the setting's name unless it was overridden.
    /// </summary>
    string SettingName { get; }

    /// <summary>
    /// The category to show, which is the setting's category unless it was overridden.
    /// </summary>
    string? SettingCategory { get; }

    /// <summary>
    /// The description to show, which is the setting's description unless it was overridden.
    /// </summary>
    string? SettingDescription { get; }

    /// <summary>
    /// Changes the value.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The setting's default value is always accepted, even if it wouldn't pass validation.</item>
    /// </list>
    /// </remarks>
    /// <param name="value">The new value, which has to be of the setting's type.</param>
    /// <returns>A successful output, or an error if the value is invalid. The current value is kept when it is.</returns>
    Output SetValue(object? value);

    /// <summary>
    /// Gets the current value.
    /// </summary>
    object? GetRawValue();
}
