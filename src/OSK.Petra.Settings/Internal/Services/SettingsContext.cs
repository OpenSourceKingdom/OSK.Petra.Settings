using OSK.Expressions.Invoker;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using OSK.Petra.Settings.Models;
using Expression = System.Linq.Expressions.Expression;

namespace OSK.Petra.Settings.Internal.Services;

internal abstract class SettingsContext(Type settingsType, string name, IEnumerable<InvokerContext> contexts) : ISettingsContext
{
    #region Variables

    protected readonly Dictionary<string, SettingsGroupInvokerContext> SubGroupContexts = contexts.OfType<SettingsGroupInvokerContext>().ToDictionary(context => context.PropertyName);
    protected readonly Dictionary<ISetting, SettingInvokerContext> SettingInvokerLookup = contexts.OfType<SettingInvokerContext>().ToDictionary(context => context.Setting);
    protected readonly Dictionary<string, SettingHandle> SettingHandleLookup = contexts.OfType<SettingInvokerContext>()
                                                                                      .ToDictionary(context => context.PropertyName, context => (SettingHandle)Activator.CreateInstance(typeof(SettingHandle<>).MakeGenericType(context.SettingType), context.Setting)!);

    #endregion

    #region ISettingsContext

    public string Name => name;

    public IEnumerable<ISettingHandle> Settings => SettingHandleLookup.Values;

    public IEnumerable<ISettingsContext> SubGroups => SubGroupContexts.Values.Select(context => context.SettingsGroup);

    public bool TrySetSettingHandleProperties<TSetting>(Expression<Func<TSetting, object?>> propertyExpression, Action<SettingHandleOverrides> configurator)
    {
        if (propertyExpression is null)
        {
            throw new ArgumentNullException(nameof(propertyExpression));
        }
        if (configurator is null)
        {
            throw new ArgumentNullException(nameof(configurator));
        }
        if (!TryGetSettingHandle(propertyExpression.Body, out var settingHandle))
        {
            return false;
        }

        var overrides = new SettingHandleOverrides();
        configurator(overrides);

        settingHandle.SettingName = string.IsNullOrWhiteSpace(overrides.Name) ? settingHandle.Setting.Name : overrides.Name;
        settingHandle.SettingDescription = string.IsNullOrWhiteSpace(overrides.Description) ? settingHandle.Setting.Description : overrides.Description;
        settingHandle.SettingCategory = string.IsNullOrWhiteSpace(overrides.Category) ? settingHandle.Setting.Category : overrides.Category;

        return true;
    }

    public object GetEffectiveSettings()
    {
        var settings = Activator.CreateInstance(settingsType)!;

        foreach (var settingHandle in Settings)
        {
            var context = SettingInvokerLookup[settingHandle.Setting];
            context.Invoker.FastInvoke(settings, [settingHandle.GetRawValue()!]);
        }
        foreach (var context in SubGroupContexts.Values)
        {
            var subGroupSettings = context.SettingsGroup.GetEffectiveSettings();
            context.Invoker.FastInvoke(settings, [subGroupSettings]);
        }

        return settings;
    }

    public void ApplyDefaults()
    {
        foreach (var settingInvokerKvp in SettingInvokerLookup)
        {
            var defaultValue = settingInvokerKvp.Value.Setting.GetDefaultValue();
            SettingHandleLookup[settingInvokerKvp.Value.PropertyName].SetValue(defaultValue);
        }
        foreach (var subGroupContext in SubGroupContexts.Values)
        {
            subGroupContext.SettingsGroup.ApplyDefaults();
        }
    }

    public void ApplySettings(object? settings)
    {
        if (!IsValidSettingsObject(settings))
        {
            return;
        }

        foreach (var settingInvokerKvp in SettingInvokerLookup)
        {
            var currentValue = settingInvokerKvp.Value.Invoker.FastInvoke(settings);

            var settingHandle = SettingHandleLookup[settingInvokerKvp.Value.PropertyName];
            settingHandle.SetValue(currentValue);
        }
        foreach (var subGroupContext in SubGroupContexts.Values)
        {
            var subGroupValue = subGroupContext.Invoker.FastInvoke(settings);
            subGroupContext.SettingsGroup.ApplySettings(subGroupValue);
        }
    }

    #endregion

    #region Helpers

    private bool IsValidSettingsObject([NotNullWhen(true)] object? settings)
    {
        var settingsObjectType = settings?.GetType();
        if (settingsObjectType is null || settingsObjectType != settingsType)
        {
            return false;
        }

        return true;
    }

    private bool TryGetSettingHandle(Expression expression, [NotNullWhen(true)] out SettingHandle? settingHandle)
    {
        var segments = GetNameSegments(expression);
        var currentContext = this;
        settingHandle = null;

        for (var i = 0; i < segments.Count; i++)
        {
            if (i >= segments.Count - 1)
            {
                return currentContext.SettingHandleLookup.TryGetValue(segments[i], out settingHandle);
            }

            if (!currentContext.SubGroupContexts.TryGetValue(segments[i], out var subGroupContextInvoker))
            {
                return false;
            }

            currentContext = subGroupContextInvoker.SettingsGroup;
        }

        return false;
    }

    private IReadOnlyList<string> GetNameSegments(Expression expression)
    {
        var segments = new List<string>();
        Expression? current = expression;

        while (current is not null)
        {
            switch (current)
            {
                case MemberExpression memberExpression:
                    segments.Add(memberExpression.Member.Name);
                    current = memberExpression.Expression;
                    break;
                // Value types are wrapped in a conversion to object
                case UnaryExpression unaryExpression:
                    current = unaryExpression.Operand;
                    break;
                default:
                    current = null;
                    break;
            }
        }

        segments.Reverse();
        return segments;
    }

    #endregion
}
