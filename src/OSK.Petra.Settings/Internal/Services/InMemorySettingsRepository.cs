using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace OSK.Petra.Settings.Internal.Services;

internal class InMemorySettingsRepository<TSettings> : ISettingsRepository<TSettings>
    where TSettings : class
{
    #region Variables

    private TSettings? _settings;

    #endregion

    #region ISettingsRepository

    public Task<Output<TSettings>> LoadAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_settings is null
            ? Out.DataNotFound<TSettings>("No settings have been saved.")
            : Out.Success(_settings));

    public Task<Output<TSettings>> SaveAsync(TSettings settings, CancellationToken cancellationToken = default)
    {
        _settings = settings;
        return Task.FromResult(Out.Success(settings));
    }

    #endregion
}
