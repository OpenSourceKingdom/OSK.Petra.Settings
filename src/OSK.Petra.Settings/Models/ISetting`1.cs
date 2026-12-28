using OSK.Operations.Outputs.Models;

namespace OSK.Petra.Settings.Models;

public interface ISetting<TValue>: ISetting
{
    TValue? DefaultValue { get; }

    Output Validate(TValue value);
}
