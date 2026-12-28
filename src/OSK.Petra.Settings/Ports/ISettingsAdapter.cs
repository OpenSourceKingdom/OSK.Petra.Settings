using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Models;
using System.Threading;
using System.Threading.Tasks;

namespace OSK.Petra.Settings.Ports;

/// <summary>
/// Connects a settings class to the game: loads and saves it, for example to a file, and applies it.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Each settings class has its own adapter, so player settings and the settings of a saved game can be stored in different places.</item>
/// <item>Register it with <see cref="ServiceCollectionExtensions.AddSettings{TSettings, TAdapter}"/>.</item>
/// <item><see cref="Configure"/> and <see cref="Apply"/> are optional, and do nothing if they aren't implemented.</item>
/// </list>
/// </remarks>
/// <typeparam name="TSettings">The settings class.</typeparam>
public interface ISettingsAdapter<TSettings>
    where TSettings : class
{
    /// <summary>
    /// Loads the saved settings.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>When nothing was saved yet, return a <see cref="OutputStatus.DataNotFound"/> output to use the defaults. Any other failure stops the workspace from opening.</item>
    /// <item>The values don't have to be checked, because they're validated when they're applied.</item>
    /// </list>
    /// </remarks>
    /// <param name="cancellationToken">Cancels loading.</param>
    Task<Output<TSettings>> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves settings, replacing the ones saved before.
    /// </summary>
    /// <param name="settings">The settings to save.</param>
    /// <param name="cancellationToken">Cancels saving.</param>
    /// <returns>The saved settings.</returns>
    Task<Output<TSettings>> SaveAsync(TSettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// Prepares the settings of a workspace that's being opened, for example to change their names with <see cref="ISettingsContext.TrySetSettingHandleProperties"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This is called each time a workspace is opened, after loading the settings and before applying them.</item>
    /// </list>
    /// </remarks>
    /// <param name="context">The workspace's settings, with the loaded values.</param>
    void Configure(ISettingsContext context)
    {
    }

    /// <summary>
    /// Uses settings in the game, for example to change the volume.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This is called each time a workspace is opened, and after changes are saved.</item>
    /// <item>The settings can be the same as last time, so check for changes first if applying them again is noticeable, such as for the screen resolution.</item>
    /// <item>Don't change the settings object, because it's shared.</item>
    /// </list>
    /// </remarks>
    /// <param name="settings">The settings to use, which are the defaults if nothing was saved yet.</param>
    void Apply(TSettings settings)
    {
    }
}
