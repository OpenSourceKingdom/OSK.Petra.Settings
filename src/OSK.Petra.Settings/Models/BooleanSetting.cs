using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;

namespace OSK.Petra.Settings.Models;

public class BooleanSetting: Setting<bool>
{
    #region Constructors

    public BooleanSetting(string name, bool defaultValue = false)
        : this(name, null, null, defaultValue)
    {
    }

    public BooleanSetting(string name, string? description, bool defaultValue = false) 
        : this (name, description, null, defaultValue)
    {
    }

    public BooleanSetting(string name, string? description, string? category, bool defaultValue = false)
        : base(name, description, category, defaultValue)
    {
    }

    #endregion

    #region Setting Overrides

    public override Output Validate(bool value)
        => Out.Success();

    #endregion
}
