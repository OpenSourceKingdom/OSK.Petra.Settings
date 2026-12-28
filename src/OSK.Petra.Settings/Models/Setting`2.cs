using System;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A base class for settings with options that decide which values are accepted.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
/// <typeparam name="TOptions">The type of the options.</typeparam>
public abstract class Setting<TValue, TOptions>: Setting<TValue>
    where TOptions: ISettingOptions
{
    #region Variables

    /// <summary>
    /// Decides which values the setting accepts.
    /// </summary>
    public TOptions Options { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a setting and validates its options.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <param name="options">Decides which values the setting accepts.</param>
    /// <exception cref="ArgumentNullException">The options are null.</exception>
    /// <exception cref="ArgumentException">The options contradict each other.</exception>
    protected Setting(string name, string? description, string? category, TValue? defaultValue, TOptions options) 
        : base(name, description, category, defaultValue)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        options.Validate();
        Options = options;
    }

    #endregion
}
