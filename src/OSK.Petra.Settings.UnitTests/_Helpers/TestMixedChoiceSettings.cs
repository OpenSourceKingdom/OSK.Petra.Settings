using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestMixedChoiceSettings
{
    [SingleChoiceSetting<int>(ChoiceProvider = typeof(TestLanguageChoiceProvider))]
    [Choice<int>(Name = "One", Value = 1)]
    public int Number { get; set; }
}
