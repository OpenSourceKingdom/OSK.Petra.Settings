using OSK.Operations.Outputs.Models;
using System.Threading;
using System.Threading.Tasks;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Ports;

public interface ISettingsRepository<TSettings>
{
    Task<Output> ApplySettingsAsync(ISettingsContext context, CancellationToken cancellationToken = default);

    Task<Output<TSettings>> SaveAsync(TSettings settings, CancellationToken cancellationToken = default);
}
