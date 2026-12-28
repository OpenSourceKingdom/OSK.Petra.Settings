using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestAudioSettings
{
    [NumericSetting<float>(Default = 0.5f, Min = 0, Max = 1)]
    public float MasterVolume { get; set; }
}