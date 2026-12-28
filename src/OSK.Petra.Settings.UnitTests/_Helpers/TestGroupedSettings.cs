using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestGroupedSettings
{
    [SettingGroup(Name = "Property Name")]
    public TestAudioGroup NamedByProperty { get; set; } = new();

    public TestAudioGroup NamedByClass { get; set; } = new();

    public TestAudioSettings UnnamedGroup { get; set; } = new();
}
