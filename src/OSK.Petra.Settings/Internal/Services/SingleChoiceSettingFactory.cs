using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;
using System;
using System.Linq;
using System.Reflection;

namespace OSK.Petra.Settings.Internal.Services;

internal class SingleChoiceSettingFactory<TValue>(IServiceProvider serviceProvider) : SettingFactory<SingleChoiceSettingAttribute<TValue>>
{
    #region SettingFactory Overrides

    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, SingleChoiceSettingAttribute<TValue>? settingAttribute)
    {
        var choices = GetChoices(propertyInfo, settingAttribute?.ChoiceProvider);

        var defaultChoice = choices.FirstOrDefault(choice => choice.IsDefault)
            ?? choices.FirstOrDefault(choice => Equals(choice.Value, initialValue))
            ?? choices.FirstOrDefault();
        var defaultValue = defaultChoice is null
            ? default
            : defaultChoice.Value;

        return new SingleChoiceSetting<TValue>(name, description, category, choices, defaultValue);
    }

    #endregion

    #region Helpers

    private SettingChoice<TValue>[] GetChoices(PropertyInfo propertyInfo, Type? choiceProviderType)
    {
        var attributeChoices = propertyInfo.GetCustomAttributes<ChoiceAttribute<TValue>>()
            .Select(choice => new SettingChoice<TValue>() { Name = choice.Name, Description = choice.Description, Value = choice.Value, IsDefault = choice.IsDefault })
            .ToArray();
        var propertyName = $"{propertyInfo.DeclaringType?.FullName}.{propertyInfo.Name}";
        if (choiceProviderType is null)
        {
            return attributeChoices.Length > 0
                ? attributeChoices
                : throw new InvalidOperationException($"The setting {propertyName} has no choices. Add choice attributes or a choice provider.");
        }

        if (attributeChoices.Length > 0)
        {
            throw new InvalidOperationException($"The setting {propertyName} has both choice attributes and a choice provider, but only one of them can be used.");
        }
        if (!typeof(ISettingChoiceProvider<TValue>).IsAssignableFrom(choiceProviderType))
        {
            throw new InvalidOperationException($"The choice provider {choiceProviderType.FullName} can not be used for the setting {propertyName} because it does not implement {nameof(ISettingChoiceProvider<TValue>)} for the type {typeof(TValue).FullName}.");
        }

        var choiceProvider = (ISettingChoiceProvider<TValue>)ActivatorUtilities.GetServiceOrCreateInstance(serviceProvider, choiceProviderType);
        return choiceProvider.GetChoices().ToArray();
    }

    #endregion
}
