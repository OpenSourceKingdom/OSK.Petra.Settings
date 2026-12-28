using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestCharSetting(string name, char defaultValue) : Setting<char>(name, null, null, defaultValue)
{
    #region Setting Overrides

    public override Output Validate(char value)
        => Out.Success();

    #endregion
}
