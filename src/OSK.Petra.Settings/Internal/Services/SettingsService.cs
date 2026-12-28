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
            new(typeof(NumericSettingFactory<>), (type, _) => Nullable.GetUnderlyingType(type) is null && type.IsNumericType()),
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
        var loadOutput = await settingsRepository.LoadAsync(cancellationToken);
        if (!loadOutput.IsSuccessful && loadOutput.StatusCode.Status != OutputStatus.DataNotFound)
        {
            return loadOutput.As<ISettingsWorkspace<TSettings>>();
        }

        IReadOnlyCollection<string> loadErrors = [];
        if (loadOutput.IsSuccessful)
        {
            var applyOutput = context.ApplySettings(loadOutput.Data);
            if (!applyOutput.IsSuccessful)
            {
                loadErrors = applyOutput.ErrorInformation.Messages;
            }
        }

        // Components are only needed to build a UI, so games that don't show their settings can leave the provider out
        var componentProvider = serviceProvider.GetService<ISettingComponentProvider>();
        return Out.Success<ISettingsWorkspace<TSettings>>(new SettingsWorkspace<TSettings>(context, loadErrors, settingsRepository, componentProvider));
    }

    #endregion

    #region Api

    public SettingsContext<TSettings> CreateSettingsContext<TSettings>()
        where TSettings: class
    {
        var settingsType = typeof(TSettings);
        var context = (SettingsContext<TSettings>)CreateSettingsContext(settingsType, null, null);
        return context;
    }

    #endregion

    #region Helpers

    private SettingsContext CreateSettingsContext(Type settingsType, PropertyInfo? groupProperty, object? initialSettings)
    {
        initialSettings ??= Activator.CreateInstance(settingsType)!;

        // These hold the sub groups' current values, so they must be rebuilt for every context rather than cached by type
        InvokerContext[] invokerContexts = [.. GetPropertyInvokerData(settingsType)
            .Select(data =>
            {
                var propertyType = data.PropertyInfo.PropertyType;
                var realType = data.PropertyInfo.GetPropertyType();
                var invoker = InvokerFactory.CreateInvoker(data.InvokerType, data.PropertyInfo);
                var initialValue = invoker.FastInvoke(initialSettings);

                var isSingleChoice = IsSingleChoiceAttribute(data.Attribute);
                if (isSingleChoice && data.Attribute!.GetType().GetGenericArguments()[0] != propertyType)
                {
                    throw new InvalidOperationException($"The single choice attribute on the setting {settingsType.FullName}.{data.PropertyInfo.Name} must be for the property's type, {propertyType.FullName}.");
                }

                if (!isSingleChoice && IsTypeCustomClass(realType))
                {
                    return (InvokerContext)new SettingsGroupInvokerContext(realType, data.PropertyInfo, invoker,
                        CreateSettingsContext(realType, data.PropertyInfo, initialValue));
                }

                var setting = GetFactory(propertyType, data.Attribute).BuildSetting(data.PropertyInfo, initialValue, data.Attribute);
                return new SettingInvokerContext(propertyType, data.PropertyInfo, invoker, setting);
            })];

        var groupName = GetGroupName(settingsType, groupProperty);
        var settingsContextType = typeof(SettingsContext<>).MakeGenericType(settingsType);
        return (SettingsContext)Activator.CreateInstance(settingsContextType, settingsType, groupName, invokerContexts)!;
    }

    private static string GetGroupName(Type settingsType, PropertyInfo? groupProperty)
    {
        var propertyGroupName = groupProperty?.GetCustomAttribute<SettingGroupAttribute>()?.Name;
        if (!string.IsNullOrWhiteSpace(propertyGroupName))
        {
            return propertyGroupName!;
        }

        var typeGroupName = settingsType.GetCustomAttribute<SettingGroupAttribute>()?.Name;
        return string.IsNullOrWhiteSpace(typeGroupName)
            ? SettingNameFormatter.FormatName(groupProperty?.Name ?? settingsType.Name)
            : typeGroupName!;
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
            throw new InvalidOperationException(Nullable.GetUnderlyingType(propertyType) is { } underlyingType
                ? $"Settings of the nullable type {underlyingType.FullName}? need a custom {nameof(SettingFactoryDescriptor)}. Use {underlyingType.FullName} instead, or register a factory that can handle it."
                : $"No factory was registered that could handle a setting of type {propertyType.FullName}.");
        }

        var factoryType = descriptor.FactoryType.IsGenericType
            ? descriptor.FactoryType.GetGenericTypeDefinition().MakeGenericType(propertyType)
            : descriptor.FactoryType;

        return (ISettingFactory)ActivatorUtilities.CreateInstance(serviceProvider, factoryType);
    }

    private static bool IsSingleChoiceAttribute(GameSettingAttribute? attribute)
        => attribute?.GetType() is { IsGenericType: true } attributeType
            && attributeType.GetGenericTypeDefinition() == typeof(SingleChoiceSettingAttribute<>);

    private bool IsTypeCustomClass(Type type)
        => !type.IsPrimitive && type != typeof(string) && type != typeof(decimal) && !type.IsEnum;

    #endregion
}
