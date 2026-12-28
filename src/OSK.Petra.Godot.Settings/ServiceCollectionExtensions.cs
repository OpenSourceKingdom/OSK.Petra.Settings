using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.Settings;

namespace OSK.Petra.Godot.Settings;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGodotGameSettings(this IServiceCollection services)
    {
        services.AddGameSettings();

        return services;
    }
}
