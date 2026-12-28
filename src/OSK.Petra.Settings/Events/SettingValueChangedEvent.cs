namespace OSK.Petra.Settings.Events;

public class SettingValueChangedEvent(object? value): SettingChangedEvent
{
    public object? NewValue => value;
}
