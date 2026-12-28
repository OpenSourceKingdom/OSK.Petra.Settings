using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestGameSettings
{
    [NumericSetting<int>(Default = 500, Min = 0, Max = 1000)]
    public int StartingGold { get; set; }

    [SingleChoiceSetting<int>]
    [Choice<int>(Name = "Low", Value = 30, IsDefault = true)]
    [Choice<int>(Name = "High", Value = 60)]
    public int FrameLimit { get; set; }

    [StringSetting(AllowNull = true, MaxLength = 10)]
    public string? PlayerName { get; set; }

    public decimal PriceModifier { get; set; }

    public TestAudioSettings Audio { get; set; } = new();

    public bool HasPlayerName => PlayerName is not null;
}