using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestLanguageSettings
{
    [SingleChoiceSetting<string>(ChoiceProvider = typeof(TestLanguageChoiceProvider))]
    public string Language { get; set; } = "fr";
}
