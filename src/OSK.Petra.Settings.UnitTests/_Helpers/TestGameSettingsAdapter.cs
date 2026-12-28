using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestGameSettingsAdapter : ISettingsAdapter<TestGameSettings>
{
    #region ISettingsAdapter

    public Task<Output<TestGameSettings>> LoadAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Out.Success(new TestGameSettings { StartingGold = 42, FrameLimit = 60 }));

    public Task<Output<TestGameSettings>> SaveAsync(TestGameSettings settings, CancellationToken cancellationToken = default)
        => Task.FromResult(Out.Success(settings));

    #endregion
}
