using System;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A base class for settings.
/// </summary>
public abstract class Setting : ISetting
{
    #region Constructors

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <exception cref="ArgumentException">The name is empty.</exception>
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

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string? Category { get; }

    /// <inheritdoc/>
    public string? Description { get; }

    /// <inheritdoc/>
    public abstract object? GetDefaultValue();

    #endregion
}
