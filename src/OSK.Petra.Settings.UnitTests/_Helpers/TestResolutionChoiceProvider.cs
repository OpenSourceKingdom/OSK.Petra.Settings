using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestResolutionChoiceProvider(TestScreen screen) : ISettingChoiceProvider<TestResolution>
{
    #region ISettingChoiceProvider

    public IEnumerable<SettingChoice<TestResolution>> GetChoices()
        => screen.Resolutions.Select(resolution => new SettingChoice<TestResolution>
        {
            Name = $"{resolution.Width} x {resolution.Height}",
            Value = resolution,
            IsDefault = resolution == screen.NativeResolution
        });

    #endregion
}
