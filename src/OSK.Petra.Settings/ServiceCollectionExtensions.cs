using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings;

/// <summary>
/// Registers the settings services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="ISettingsService"/>, <see cref="ISettingsProvider{TSettings}"/> and a default <see cref="ISettingsAdapter{TSettings}"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The default adapter only keeps settings in memory, so they're lost when the game closes. To store them, or to apply them to the game, use <see cref="AddSettings{TSettings, TAdapter}"/>.</item>
    /// <item>To show settings in a UI, also register an <see cref="ISettingComponentProvider"/>.</item>
    /// <item>To support other property types, register a <see cref="Models.SettingFactoryDescriptor"/> for each of them.</item>
    /// </list>
    /// </remarks>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddGameSettings(this IServiceCollection services)
    {
        services.TryAddTransient<ISettingsService, SettingsService>();
        services.TryAddSingleton(typeof(ISettingsAdapter<>), typeof(InMemorySettingsAdapter<>));
        services.TryAddSingleton(typeof(ISettingsProvider<>), typeof(SettingsProvider<>));

        return services;
    }

    /// <summary>
    /// Registers the adapter that loads, saves and applies a settings class.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Call this once for each settings class you want to store or apply, along with <see cref="AddGameSettings"/>, in any order.</item>
    /// <item>The adapter is transient, so a new one is created each time a workspace is opened. If yours keeps settings in memory, register it as a singleton yourself instead.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="TSettings">The settings class.</typeparam>
    /// <typeparam name="TAdapter">The adapter for the settings class.</typeparam>
    /// <param name="services">The service collection to add the adapter to.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSettings<TSettings, TAdapter>(this IServiceCollection services)
        where TSettings : class
        where TAdapter : class, ISettingsAdapter<TSettings>
        => services.AddTransient<ISettingsAdapter<TSettings>, TAdapter>();
}
