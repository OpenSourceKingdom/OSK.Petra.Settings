using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestWrongProviderSettings
{
    [SingleChoiceSetting<int>(ChoiceProvider = typeof(TestLanguageChoiceProvider))]
    public int Number { get; set; }
}
