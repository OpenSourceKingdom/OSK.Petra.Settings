namespace OSK.Petra.Settings.Models;

public interface ISetting
{
    string Name { get; }

    string? Description { get; }

    string? Category { get; }

    object? GetDefaultValue();
}
