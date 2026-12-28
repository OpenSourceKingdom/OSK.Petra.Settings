namespace OSK.Petra.Settings.Models;

public class SettingChoice<TValue>
{
    public string? Name { get; set; }

    public string? Description { get; set; }

    public TValue Value { get; set; } = default!;
}
