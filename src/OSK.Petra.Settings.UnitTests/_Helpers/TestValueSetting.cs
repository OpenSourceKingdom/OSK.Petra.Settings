using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests._Helpers;

public class TestValueSetting<TValue>(string name, TValue? defaultValue) : Setting<TValue>(name, null, null, defaultValue)
{
    #region Setting Overrides

    public override Output Validate(TValue value)
        => Out.Success();

    #endregion
}
