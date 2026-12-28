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
    /// Registers <see cref="ISettingsService"/> and a default <see cref="ISettingsRepository{TSettings}"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The default repository only keeps settings in memory, so they're lost when the game closes. To store them, register your own <see cref="ISettingsRepository{TSettings}"/>, before or after this call.</item>
    /// <item>To show settings in a UI, also register an <see cref="ISettingComponentProvider"/>.</item>
    /// <item>To support other property types, register a <see cref="Models.SettingFactoryDescriptor"/> for each of them.</item>
    /// </list>
    /// </remarks>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddGameSettings(this IServiceCollection services)
    {
        services.TryAddTransient<ISettingsService, SettingsService>();
        services.TryAddSingleton(typeof(ISettingsRepository<>), typeof(InMemorySettingsRepository<>));

        return services;
    }
}
