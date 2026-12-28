namespace OSK.Petra.Settings.Models;

public interface ISettingsGroupContext<TSettings>: ISettingsContext
{
    TSettings GetSettings();
}
