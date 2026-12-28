using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Settings;

namespace OSK.Petra.Godot.Settings;

/// <summary>
/// Registers the settings services for Godot.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the settings services from <see cref="OSK.Petra.Settings.ServiceCollectionExtensions.AddGameSettings"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>To show settings in a UI, also register your <see cref="Scripts.GodotSettingsComponentProvider"/> node as the <see cref="OSK.Petra.Settings.Ports.ISettingComponentProvider"/>.</item>
    /// </list>
    /// </remarks>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddGodotGameSettings(this IServiceCollection services)
    {
        services.AddGameSettings();

        return services;
    }
}
