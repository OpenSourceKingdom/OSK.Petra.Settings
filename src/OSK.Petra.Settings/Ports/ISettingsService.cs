using OSK.Operations.Outputs.Models;
using System.Threading;
using System.Threading.Tasks;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

public interface ISettingsService
{
    Task<Output<ISettingsWorkspace<TSettings>>> OpenWorkspaceAsync<TSettings>(CancellationToken cancellationToken = default)
        where TSettings : class;
}
