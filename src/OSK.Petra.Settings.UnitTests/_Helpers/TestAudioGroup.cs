using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

[SettingGroup(Name = "Class Name")]
public class TestAudioGroup
{
    public bool IsMuted { get; set; }
}
