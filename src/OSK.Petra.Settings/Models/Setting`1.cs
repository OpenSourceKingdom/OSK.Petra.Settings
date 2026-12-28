using OSK.Operations.Outputs.Models;

namespace OSK.Petra.Settings.Models;

public abstract class Setting<TValue>: Setting, ISetting<TValue>
{
    #region Constructors

    protected Setting(string name, string? description, string? category, TValue? defaultValue)
        : base(name, description, category)
    {
        DefaultValue = defaultValue;
    }

    #endregion

    #region ISetting

    public TValue? DefaultValue { get; }

    public abstract Output Validate(TValue value);

    public override object? GetDefaultValue()
        => DefaultValue;

    #endregion
}
