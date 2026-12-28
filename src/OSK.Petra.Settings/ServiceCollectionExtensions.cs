using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Ports;

namespace OSK.Petra.Settings;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGameSettings(this IServiceCollection services)
    {
        services.AddTransient<ISettingsService, SettingsService>();

        return services;
    }
}
