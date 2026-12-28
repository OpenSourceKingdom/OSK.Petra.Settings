using OSK.Expressions.Invoker;
using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using OSK.Petra.Settings.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using Expression = System.Linq.Expressions.Expression;

namespace OSK.Petra.Settings.Internal.Services;

internal abstract class SettingsContext(Type settingsType, string name, IEnumerable<InvokerContext> contexts) : ISettingsContext
{
    #region Variables

    protected readonly Dictionary<string, SettingsGroupInvokerContext> SubGroupContexts = contexts.OfType<SettingsGroupInvokerContext>().ToDictionary(context => context.Property.Name);
    protected readonly Dictionary<ISetting, SettingInvokerContext> SettingInvokerLookup = contexts.OfType<SettingInvokerContext>().ToDictionary(context => context.Setting);
    protected readonly Dictionary<string, SettingHandle> SettingHandleLookup = contexts.OfType<SettingInvokerContext>()
                                                                                      .ToDictionary(context => context.Property.Name, context => (SettingHandle)Activator.CreateInstance(typeof(SettingHandle<>).MakeGenericType(context.SettingType), context.Setting, context.Property)!);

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
            SettingHandleLookup[settingInvokerKvp.Value.Property.Name].SetValue(defaultValue);
        }
        foreach (var subGroupContext in SubGroupContexts.Values)
        {
            subGroupContext.SettingsGroup.ApplyDefaults();
        }
    }

    public Output ApplySettings(object? settings)
    {
        if (settings is null || !settingsType.IsInstanceOfType(settings))
        {
            return Out.InvalidRequest($"Unable to apply settings to {Name} because the settings used were of type {settings?.GetType().FullName ?? "null"} but settings of type {settingsType.FullName} were expected.");
        }

        var errors = new List<string>();

        foreach (var settingInvokerKvp in SettingInvokerLookup)
        {
            var currentValue = settingInvokerKvp.Value.Invoker.FastInvoke(settings);

            var settingHandle = SettingHandleLookup[settingInvokerKvp.Value.Property.Name];
            var setValueOutput = settingHandle.SetValue(currentValue);
            if (!setValueOutput.IsSuccessful)
            {
                errors.AddRange(setValueOutput.ErrorInformation.Messages);
            }
        }
        foreach (var subGroupContext in SubGroupContexts.Values)
        {
            var subGroupValue = subGroupContext.Invoker.FastInvoke(settings);
            // Stored settings from an older version of the game may not have the group yet
            if (subGroupValue is null)
            {
                continue;
            }

            var subGroupOutput = subGroupContext.SettingsGroup.ApplySettings(subGroupValue);
            if (!subGroupOutput.IsSuccessful)
            {
                errors.AddRange(subGroupOutput.ErrorInformation.Messages);
            }
        }

        return errors.Count is 0
            ? Out.Success()
            : Out.Error(OutputStatus.InvalidRequest, errors);
    }

    #endregion

    #region Helpers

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
