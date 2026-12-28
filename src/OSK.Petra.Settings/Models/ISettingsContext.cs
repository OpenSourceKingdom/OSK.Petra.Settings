using OSK.Operations.Outputs.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// Holds the current values of a group of settings, and of the groups inside it.
/// </summary>
public interface ISettingsContext
{
    /// <summary>
    /// The group's display name.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The settings directly in this group.
    /// </summary>
    IEnumerable<ISettingHandle> Settings { get; }

    /// <summary>
    /// The groups inside this group.
    /// </summary>
    IEnumerable<ISettingsContext> SubGroups { get; }

    /// <summary>
    /// Changes the current values to the ones on a settings object.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Every valid value is applied, even if others are invalid. Invalid ones keep their current value.</item>
    /// <item>Groups that are null on the object keep their current values.</item>
    /// </list>
    /// </remarks>
    /// <param name="settings">An object of the settings class the context was created for.</param>
    /// <returns>A successful output, or the errors for all of the invalid values.</returns>
    Output ApplySettings(object? settings);

    /// <summary>
    /// Changes how a setting is shown, for example to translate its name.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Anything that's left empty goes back to the setting's own value.</item>
    /// <item>Do this before creating components, because they don't pick up changes afterwards.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TSetting">The settings class the context was created for.</typeparam>
    /// <param name="propertyExpression">Selects the property, for example <c>settings => settings.Audio.MasterVolume</c>.</param>
    /// <param name="configurator">Sets the overrides.</param>
    /// <returns>Whether the property is a setting in this context.</returns>
    /// <exception cref="ArgumentNullException">One of the parameters is null.</exception>
    bool TrySetSettingHandleProperties<TSetting>(Expression<Func<TSetting, object?>> propertyExpression, Action<SettingHandleOverrides> configurator);

    /// <summary>
    /// Changes every value in this group, and the groups inside it, to its default.
    /// </summary>
    void ApplyDefaults();

    /// <summary>
    /// Creates a settings object from the current values.
    /// </summary>
    object GetEffectiveSettings();
}
