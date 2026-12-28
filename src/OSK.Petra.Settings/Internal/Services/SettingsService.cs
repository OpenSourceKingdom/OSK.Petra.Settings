using Microsoft.Extensions.DependencyInjection;
using OSK.Expressions.Invoker;
using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings.Internal.Services;

internal class SettingsService(IEnumerable<SettingFactoryDescriptor> customFactoryDescriptors, IServiceProvider serviceProvider) : ISettingsService
{
    #region Variables

    private static List<SettingFactoryDescriptor> _defaultFactoryDescriptors =
        [
            // An explicit choice attribute must win over the factories that only match on the property type
            new(typeof(SingleChoiceSettingFactory<>), (_, gameSettingAttribute) => IsSingleChoiceAttribute(gameSettingAttribute)),
            new(typeof(BooleanSettingFactory), (type, _) => type == typeof(bool)),
            new(typeof(StringSettingFactory), (type, _) => type == typeof(string)),
            new(typeof(NumericSettingFactory<>), (type, _) => type.IsNumericType()),
            new(typeof(SingleChoiceSettingFactory<>), (type, gameSettingAttribute)
                =>
                {
                    var attributeType = gameSettingAttribute?.GetType();
                    if (attributeType is null)
                    {
                        return false;
                    }

                    var genericType = attributeType.IsGenericType
                        ? attributeType.GetGenericArguments()[0]
                        : null;

                    return genericType is null
                        ? false
                        : genericType.IsAssignableFrom(type);
                }),
        ];

    #endregion

    #region ISettingsService

    public async Task<Output<ISettingsWorkspace<TSettings>>> OpenWorkspaceAsync<TSettings>(CancellationToken cancellationToken = default) 
        where TSettings : class
    {
        var context = CreateSettingsContext<TSettings>();

        var settingsRepository = serviceProvider.GetRequiredService<ISettingsRepository<TSettings>>();
        var applySettingsOutput = await settingsRepository.ApplySettingsAsync(context, cancellationToken);
        if (!applySettingsOutput.IsSuccessful)
        {
            return applySettingsOutput.As<ISettingsWorkspace<TSettings>>();
        }

        var workspace = (ISettingsWorkspace<TSettings>)ActivatorUtilities.CreateInstance<SettingsWorkspace<TSettings>>(serviceProvider, context);
        return Out.Success(workspace);
    }

    #endregion

    #region Api

    public SettingsContext<TSettings> CreateSettingsContext<TSettings>()
        where TSettings: class
    {
        var settingsType = typeof(TSettings);
        var context = (SettingsContext<TSettings>)CreateSettingsContext(settingsType, null);
        return context;
    }

    #endregion

    #region Helpers

    private SettingsContext CreateSettingsContext(Type settingsType, string? settingGroupName)
    {
        // These hold the sub groups' current values, so they must be rebuilt for every context rather than cached by type
        InvokerContext[] invokerContexts = [.. GetPropertyInvokerData(settingsType)
            .Select(data =>
            {
                var realType = data.PropertyInfo.GetPropertyType();

                if (IsTypeCustomClass(realType))
                {
                    return (InvokerContext)new SettingsGroupInvokerContext(realType, data.PropertyInfo.Name,
                        InvokerFactory.CreateInvoker(data.InvokerType, data.PropertyInfo), CreateSettingsContext(realType, data.PropertyInfo.Name));
                }

                var factory = GetFactory(data.PropertyInfo.PropertyType, data.Attribute);
                var setting = factory.BuildSetting(data.PropertyInfo, data.Attribute);
                return new SettingInvokerContext(realType, data.PropertyInfo.Name, InvokerFactory.CreateInvoker(data.InvokerType, data.PropertyInfo), setting);
            })];

        var groupAttribute = settingsType.GetCustomAttribute<SettingGroupAttribute>();
        var groupName = string.IsNullOrWhiteSpace(groupAttribute?.Name)
            ? SettingNameFormatter.FormatName(string.IsNullOrWhiteSpace(settingGroupName) ? settingsType.Name : settingGroupName)
            : groupAttribute!.Name!;

        var settingsContextType = typeof(SettingsContext<>).MakeGenericType(settingsType);
        return (SettingsContext)Activator.CreateInstance(settingsContextType, settingsType, groupName, invokerContexts)!;
    }

    private IEnumerable<(Type InvokerType, PropertyInfo PropertyInfo, GameSettingAttribute? Attribute)> GetPropertyInvokerData(Type type)
    {
        var currentType = type;
        while (currentType != null && currentType != typeof(object))
        {
            var settingProperties = currentType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var property in settingProperties)
            {
                if (!property.CanWrite)
                {
                    continue;
                }

                var attribute = property.GetCustomAttributes().OfType<GameSettingAttribute>().FirstOrDefault();
                yield return new(currentType, property, attribute);
            }

            currentType = currentType.BaseType;
        }
    }

    private ISettingFactory GetFactory(Type propertyType, GameSettingAttribute? attribute)
    {
        var descriptor = customFactoryDescriptors.Concat(_defaultFactoryDescriptors).FirstOrDefault(descriptor => descriptor.CanHandleProperty(propertyType, attribute));
        if (descriptor is null)
        {
            throw new InvalidOperationException($"No factory was registered that could handle a setting of type {propertyType.FullName}.");
        }

        var factoryType = descriptor.FactoryType.IsGenericType
            ? descriptor.FactoryType.GetGenericTypeDefinition().MakeGenericType(propertyType)
            : descriptor.FactoryType;

        return (ISettingFactory)Activator.CreateInstance(factoryType)!;
    }

    private static bool IsSingleChoiceAttribute(GameSettingAttribute? attribute)
        => attribute?.GetType() is { IsGenericType: true } attributeType
            && attributeType.GetGenericTypeDefinition() == typeof(SingleChoiceSettingAttribute<>);

    private bool IsTypeCustomClass(Type type)
        => !type.IsPrimitive && type != typeof(string) && type != typeof(decimal) && !type.IsEnum;

    #endregion
}
