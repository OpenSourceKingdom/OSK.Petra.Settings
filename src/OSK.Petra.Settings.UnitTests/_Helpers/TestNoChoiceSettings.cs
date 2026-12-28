using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestNoChoiceSettings
{
    [SingleChoiceSetting<int>]
    public int Number { get; set; }
}
