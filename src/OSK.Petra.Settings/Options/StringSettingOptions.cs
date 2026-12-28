using System;

namespace OSK.Petra.Settings.Options;

/// <summary>
/// Decides which text a setting accepts.
/// </summary>
public class StringSettingOptions: ISettingOptions
{
    #region Static

    /// <summary>
    /// Options that accept any length, null and empty values.
    /// </summary>
    public static StringSettingOptions Default => new()
    {
        IsSensitive = false,
        AllowEmpty = true,
        AllowNull = true,
        MinLength = null,
        MaxLength = null,
        ValidationPattern = null,
        ValidationFailedMessage = null
    };

    #endregion

    #region Variables

    /// <summary>
    /// Whether the value can be null.
    /// </summary>
    public bool AllowNull {  get; init; }

    /// <summary>
    /// Whether the value can be empty or only whitespace.
    /// </summary>
    public bool AllowEmpty { get; init; }
   
    /// <summary>
    /// The lowest number of characters, or null for no limit.
    /// </summary>
    public int? MinLength { get; init; }

    /// <summary>
    /// The highest number of characters, or null for no limit.
    /// </summary>
    public int? MaxLength { get; init; }

    /// <summary>
    /// Whether the value should be hidden when it's shown in a UI, like a password.
    /// </summary>
    public bool IsSensitive { get; init; }

    /// <summary>
    /// A regular expression that values have to match, instead of the one for the setting's input type.
    /// </summary>
    public string? ValidationPattern { get; init; }

    /// <summary>
    /// The error to use when a value doesn't match the pattern.
    /// </summary>
    public string? ValidationFailedMessage { get; init; }

    #endregion

    #region Helpers

    /// <inheritdoc/>
    public void Validate()
    {
        if (MinLength.HasValue && MaxLength.HasValue && MinLength > MaxLength)
        {
            throw new ArgumentException($"The string setting min length {MinLength.Value} can not be greater than the max length {MaxLength.Value}");
        }
    }

    #endregion
}
