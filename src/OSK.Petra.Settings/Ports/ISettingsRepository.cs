using OSK.Operations.Outputs.Models;
using System.Threading;
using System.Threading.Tasks;

namespace OSK.Petra.Settings.Ports;

/// <summary>
/// Loads and saves a settings class, for example to a file.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Each settings class has its own repository, so player settings and the settings of a saved game can be stored in different places.</item>
/// </list>
/// </remarks>
/// <typeparam name="TSettings">The settings class.</typeparam>
public interface ISettingsRepository<TSettings>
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
}
