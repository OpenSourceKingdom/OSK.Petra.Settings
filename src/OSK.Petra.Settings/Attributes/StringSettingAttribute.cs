using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Describes a text setting and what can be entered for it.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Null and empty values are rejected unless <see cref="AllowNull"/> and <see cref="AllowEmpty"/> are set. String properties without this attribute allow any text.</item>
/// </list>
/// </remarks>
public class StringSettingAttribute: GameSettingAttribute<string>
{
    #region Variables

    private int? _minLength;
    private int? _maxLength;

    /// <summary>
    /// Whether the value can be null.
    /// </summary>
    public bool AllowNull { get; set; }

    /// <summary>
    /// Whether the value can be empty or only whitespace.
    /// </summary>
    public bool AllowEmpty { get; set; }

    /// <summary>
    /// The lowest number of characters. There's no lower limit when it isn't set.
    /// </summary>
    public int MinLength
    {
        get => _minLength.GetValueOrDefault();
        set => _minLength = value;
    }

    /// <summary>
    /// The highest number of characters. There's no upper limit when it isn't set.
    /// </summary>
    public int MaxLength
    {
        get => _maxLength.GetValueOrDefault();
        set => _maxLength = value;
    }

    /// <summary>
    /// The kind of text that can be entered. Spaces aren't allowed by the default, <see cref="StringInputType.AlphaNumeric"/>.
    /// </summary>
    public StringInputType InputType { get; set; } = StringInputType.AlphaNumeric;
    
    /// <summary>
    /// Whether the value should be hidden when it's shown in a UI, like a password.
    /// </summary>
    public bool IsSensitive { get; set; }

    /// <summary>
    /// A regular expression that values have to match, instead of the one for <see cref="InputType"/>.
    /// </summary>
    public string? ValidationPattern { get; set; }

    /// <summary>
    /// The error to use when a value doesn't match the pattern.
    /// </summary>
    public string? ValidationFailedMessage { get; set; }

    #endregion

    #region Helpers

    /// <summary>
    /// Creates the setting options for the attribute's values.
    /// </summary>
    public StringSettingOptions GetOptions()
        => new()
        {
            MaxLength = _maxLength,
            MinLength = _minLength,
            AllowEmpty = AllowEmpty,
            AllowNull = AllowNull,
            IsSensitive = IsSensitive,
            ValidationPattern = ValidationPattern,
            ValidationFailedMessage = ValidationFailedMessage
        };

    #endregion
}
