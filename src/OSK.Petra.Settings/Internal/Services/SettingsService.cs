using Microsoft.Extensions.DependencyInjection;
using OSK.Expressions.Invoker;
using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System;
using System.Collections;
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

        var settingsAdapter = serviceProvider.GetRequiredService<ISettingsAdapter<TSettings>>();
        var loadOutput = await settingsAdapter.LoadAsync(cancellationToken);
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

        settingsAdapter.Configure(context);

        // Components are only needed to build a UI, so games that don't show their settings can leave the provider out
        var componentProvider = serviceProvider.GetService<ISettingComponentProvider>();

        // A game can register its own provider, which is then responsible for its own updates
        var settingsProvider = serviceProvider.GetService<ISettingsProvider<TSettings>>() as SettingsProvider<TSettings>;
        var workspace = new SettingsWorkspace<TSettings>(context, loadErrors, settingsAdapter, componentProvider, settingsProvider);
        settingsProvider?.SetCurrent(workspace.GetCurrentSettings());
        settingsAdapter.Apply(workspace.GetCurrentSettings());

        return Out.Success<ISettingsWorkspace<TSettings>>(workspace);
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

                // A custom factory can handle a class or struct that would otherwise be a group
                var hasCustomFactory = customFactoryDescriptors.Any(descriptor => descriptor.CanHandleProperty(propertyType, data.Attribute));
                if (!isSingleChoice && !hasCustomFactory && IsTypeCustomClass(realType))
                {
                    if (!CanBeGroup(realType))
                    {
                        throw new InvalidOperationException($"The setting {settingsType.FullName}.{data.PropertyInfo.Name} can not be a group of settings because its type, {realType.FullName}, is a collection, has no public parameterless constructor, or has no public properties with a setter. Use a settings class instead, or register a {nameof(SettingFactoryDescriptor)} that can handle it.");
                    }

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
        var propertyNames = new HashSet<string>();
        var currentType = type;
        while (currentType != null && currentType != typeof(object))
        {
            var settingProperties = currentType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            foreach (var property in settingProperties)
            {
                // An overridden property is declared on several classes, but it's only one setting
                if (property.GetGetMethod() is null || property.GetSetMethod() is null || property.GetIndexParameters().Length > 0 || !propertyNames.Add(property.Name))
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

    // Other types would lose their value, because groups are rebuilt from the properties inside them
    private bool CanBeGroup(Type type)
        => !typeof(IEnumerable).IsAssignableFrom(type)
            && !type.IsAbstract
            && (type.IsValueType || type.GetConstructor(Type.EmptyTypes) is not null)
            && GetPropertyInvokerData(type).Any();

    private bool IsTypeCustomClass(Type type)
        => !type.IsPrimitive && type != typeof(string) && type != typeof(decimal) && !type.IsEnum;

    #endregion
}
