using System;

namespace OSK.Petra.Settings.Models;

public abstract class Setting : ISetting
{
    #region Constructors

    protected Setting(string name, string? description, string? category)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A setting must have a name.", nameof(name));
        }

        Name = name;
        Description = description;
        Category = category;
    }

    #endregion

    #region ISetting

    public string Name { get; }

    public string? Category { get; }

    public string? Description { get; }

    public abstract object? GetDefaultValue();

    #endregion
}
