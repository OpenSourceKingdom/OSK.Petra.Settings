using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestWrongAttributeTypeSettings
{
    [SingleChoiceSetting<string>(ChoiceProvider = typeof(TestLanguageChoiceProvider))]
    public int Number { get; set; }
}
