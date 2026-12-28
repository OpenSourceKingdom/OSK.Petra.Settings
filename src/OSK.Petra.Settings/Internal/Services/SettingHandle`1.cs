using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingHandle<TValue>(ISetting<TValue> setting)
    : SettingHandle(setting), ISettingHandle<TValue>
{
    #region SettingHandle Overrides

    public TValue? CurrentValue { get; private set; } = setting.DefaultValue;

    public override Output SetValue(object? value)
    {
        var isAllowedNull = value is null && default(TValue) is null;
        if (!isAllowedNull && value is not TValue)
        {
            return Out.InvalidRequest($"Unable to set value for setting {SettingName} because the value used was of type {value?.GetType().FullName} but a value of type {typeof(TValue).FullName} was expected.");
        }

        var typedValue = (TValue)value!;
        var validationOutput = setting.Validate(typedValue);
        if (validationOutput.IsSuccessful)
        {
            CurrentValue = typedValue;
            TriggerChangeEvent(CurrentValue);
        }

        return validationOutput;
    }

    public override object? GetRawValue()
        => CurrentValue;

    #endregion
}
