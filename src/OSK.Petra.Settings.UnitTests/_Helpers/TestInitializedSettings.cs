using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestInitializedSettings
{
    public bool VSync { get; set; } = true;

    [NumericSetting<int>(Default = 5)]
    public int Lives { get; set; } = 3;

    [SingleChoiceSetting<TestQuality>]
    [Choice<TestQuality>(Name = "Low", Value = TestQuality.Low)]
    [Choice<TestQuality>(Name = "High", Value = TestQuality.High)]
    public TestQuality Quality { get; set; } = TestQuality.High;

    [SingleChoiceSetting<int>]
    [Choice<int>(Name = "One", Value = 1)]
    [Choice<int>(Name = "Two", Value = 2)]
    public int Unmatched { get; set; } = 7;

    public TestAudioGroup Audio { get; set; } = new() { IsMuted = true };
}
