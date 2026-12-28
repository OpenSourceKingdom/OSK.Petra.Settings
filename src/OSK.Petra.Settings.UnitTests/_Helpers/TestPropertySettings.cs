using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestPropertySettings : TestPropertySettingsBase
{
    [GameSetting<int>(Default = 5)]
    public override int Lives { get; set; }

    public int Score { get; private set; } = 1;
}
