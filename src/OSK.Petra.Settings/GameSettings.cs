using OSK.Petra.Settings.Internal.Services;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

public static class GameSettings
{
    #region Api

    public static ISettingsGroupContext<TSettings> CreateSettingsContext<TSettings>(TSettings? settings = null)
        where TSettings : class
    {
        var settingsService = new SettingsService([], null!);
        var context = settingsService.CreateSettingsContext<TSettings>();

        if (settings is null)
        {
            context.ApplyDefaults();
        }
        else
        {
            context.ApplySettings(settings);
        }

        return context;
    }

    #endregion
}
