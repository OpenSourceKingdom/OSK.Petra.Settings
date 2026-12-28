using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestLanguageChoiceProvider : ISettingChoiceProvider<string>
{
    #region ISettingChoiceProvider

    public IEnumerable<SettingChoice<string>> GetChoices()
        => [new() { Name = "English", Value = "en" }, new() { Name = "French", Value = "fr" }];

    #endregion
}
