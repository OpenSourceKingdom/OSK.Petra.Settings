namespace OSK.Petra.Settings.Models;

public interface ISettingHandle<TValue>
{
    TValue? CurrentValue { get; }
}
