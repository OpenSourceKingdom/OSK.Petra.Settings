using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace OSK.Petra.Settings.Models;

public interface ISettingsContext
{
    string Name { get; }

    IEnumerable<ISettingHandle> Settings { get; }

    IEnumerable<ISettingsContext> SubGroups { get; }

    void ApplySettings(object? settings);

    bool TrySetSettingHandleProperties<TSetting>(Expression<Func<TSetting, object?>> propertyExpression, Action<SettingHandleOverrides> configurator);

    void ApplyDefaults();

    object GetEffectiveSettings();
}
