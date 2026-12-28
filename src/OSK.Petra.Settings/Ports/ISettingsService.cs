using OSK.Operations.Outputs.Models;
using System.Threading;
using System.Threading.Tasks;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

/// <summary>
/// The entry point for loading, changing and saving settings.
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Loads settings and opens a workspace to change them in.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Settings that were never saved start with their defaults.</item>
    /// <item>Saved values that are invalid are replaced by their defaults and reported in <see cref="ISettingsWorkspace{TSettings}.LoadErrors"/>.</item>
    /// <item>Each workspace has its own values. Changes in one aren't seen by another that's already open.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TSettings">The settings class. It needs a public parameterless constructor.</typeparam>
    /// <param name="cancellationToken">Cancels loading.</param>
    /// <returns>The workspace, or the repository's error if the settings couldn't be loaded.</returns>
    /// <exception cref="System.InvalidOperationException">The class has a property with a type that isn't supported.</exception>
    Task<Output<ISettingsWorkspace<TSettings>>> OpenWorkspaceAsync<TSettings>(CancellationToken cancellationToken = default)
        where TSettings : class;
}
