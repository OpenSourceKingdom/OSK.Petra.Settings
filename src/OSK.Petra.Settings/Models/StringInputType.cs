namespace OSK.Petra.Settings.Models;

/// <summary>
/// The kind of text a setting accepts.
/// </summary>
public enum StringInputType
{
    /// <summary>
    /// Letters and spaces.
    /// </summary>
    Text,

    /// <summary>
    /// Digits.
    /// </summary>
    Numbers,

    /// <summary>
    /// Letters and digits, without spaces.
    /// </summary>
    AlphaNumeric,

    /// <summary>
    /// An email address.
    /// </summary>
    Email,
    
    /// <summary>
    /// A phone number: digits, spaces and the characters <c>+ - ( )</c>.
    /// </summary>
    PhoneNumber,

    /// <summary>
    /// Any text. Used for string properties without a <see cref="Attributes.StringSettingAttribute"/>.
    /// </summary>
    Any
}
