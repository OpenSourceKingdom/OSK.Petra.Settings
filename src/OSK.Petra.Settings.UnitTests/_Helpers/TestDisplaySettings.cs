using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestDisplaySettings
{
    [SingleChoiceSetting<TestResolution>(ChoiceProvider = typeof(TestResolutionChoiceProvider))]
    public TestResolution Resolution { get; set; }
}
