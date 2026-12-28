using OSK.Operations.Outputs.Models;
using System;

namespace OSK.Petra.Settings.Models;

public interface ISettingHandle
{
    event Action<object?>? OnSettingChanged;

    ISetting Setting { get; }

    string SettingName { get; }

    string? SettingCategory { get; }

    string? SettingDescription { get; }

    Output SetValue(object? value);

    object? GetRawValue();
}
