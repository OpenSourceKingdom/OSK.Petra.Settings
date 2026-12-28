using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Events;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// Lets settings be changed, and then applied or undone together.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Changes are made to <see cref="Context"/>, either by code or by the components from <see cref="GetSettingsContainer"/>. They aren't saved until they're applied.</item>
/// </list>
/// </remarks>
/// <typeparam name="TSettings">The settings class.</typeparam>
public interface ISettingsWorkspace<TSettings>
{
    /// <summary>
    /// Raised when something happens in the workspace.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item><see cref="SettingsAppliedEvent{TSettings}"/> is raised after new settings were applied to the game by <see cref="Ports.ISettingsAdapter{TSettings}.Apply"/>.</item>
    /// <item>Opening a workspace doesn't raise an event, so use <see cref="GetCurrentSettings"/> for the settings the game starts with.</item>
    /// </list>
    /// </remarks>
    event Action<SettingWorkspaceEvent>? OnEvent;

    /// <summary>
    /// The values being changed.
    /// </summary>
    ISettingsGroupContext<TSettings> Context { get; }

    /// <summary>
    /// The errors for saved values that were invalid when the workspace was opened. Those settings use their defaults.
    /// </summary>
    IReadOnlyCollection<string> LoadErrors { get; }

    /// <summary>
    /// Creates the UI components for all of the settings.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>New components are created on every call.</item>
    /// </list>
    /// </remarks>
    /// <exception cref="InvalidOperationException">No <see cref="Ports.ISettingComponentProvider"/> was registered.</exception>
    ISettingsContainer GetSettingsContainer();

    /// <summary>
    /// Gets the settings that were last applied, without any changes made since.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Don't change the returned object, because <see cref="UndoSettingChanges"/> goes back to its values.</item>
    /// </list>
    /// </remarks>
    TSettings GetCurrentSettings();

    /// <summary>
    /// Changes all values back to the settings that were last applied.
    /// </summary>
    void UndoSettingChanges();

    /// <summary>
    /// Changes all values to their defaults, then applies and saves them.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>If saving fails, the defaults aren't applied, but they stay in <see cref="Context"/> so it can be tried again or undone.</item>
    /// </list>
    /// </remarks>
    /// <param name="cancellationToken">Cancels saving.</param>
    /// <returns>The saved settings, or the adapter's error.</returns>
    Task<Output<TSettings>> ApplyDefaultSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Applies and saves the changes.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>If saving fails, the changes aren't applied, but they stay in <see cref="Context"/> so it can be tried again or undone.</item>
    /// </list>
    /// </remarks>
    /// <param name="cancellationToken">Cancels saving.</param>
    /// <returns>The saved settings, or the adapter's error.</returns>
    Task<Output<TSettings>> ApplySettingsAsync(CancellationToken cancellationToken = default);
}
