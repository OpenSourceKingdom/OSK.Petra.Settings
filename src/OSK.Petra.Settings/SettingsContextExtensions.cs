using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings;

public static class SettingsContextExtensions
{
    public static TSettings GetEffectiveSettings<TSettings>(this ISettingsContext context)
        => (TSettings)context.GetEffectiveSettings();
}
