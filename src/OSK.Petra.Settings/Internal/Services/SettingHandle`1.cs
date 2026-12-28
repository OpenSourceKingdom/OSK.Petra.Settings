using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Models;
using System.Collections.Generic;
using System.Reflection;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingHandle<TValue>(ISetting<TValue> setting, PropertyInfo property)
    : SettingHandle(setting, property), ISettingHandle<TValue>
{
    #region ISettingHandle

    public TValue? CurrentValue { get; private set; } = setting.DefaultValue;

    #endregion

    #region SettingHandle Overrides

    public override Output SetValue(object? value)
    {
        var isAllowedNull = value is null && default(TValue) is null;
        if (!isAllowedNull && value is not TValue)
        {
            return Out.InvalidRequest($"Unable to set value for setting {SettingName} because the value used was of type {value?.GetType().FullName ?? "null"} but a value of type {typeof(TValue).FullName} was expected.");
        }

        var typedValue = (TValue)value!;

        // Defaults don't have to pass validation (e.g. a required name with no default), but resetting to one must always work
        if (!EqualityComparer<TValue?>.Default.Equals(typedValue, setting.DefaultValue))
        {
            var validationOutput = setting.Validate(typedValue);
            if (!validationOutput.IsSuccessful)
            {
                return validationOutput;
            }
        }

        if (!EqualityComparer<TValue?>.Default.Equals(typedValue, CurrentValue))
        {
            CurrentValue = typedValue;
            TriggerChangeEvent(CurrentValue);
        }

        return Out.Success();
    }

    public override object? GetRawValue()
        => CurrentValue;

    #endregion
}
