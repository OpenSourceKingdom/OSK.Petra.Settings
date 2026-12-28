namespace OSK.Petra.Settings.Models;

public enum StringInputType
{
    /// <summary>
    /// Input only receives text
    /// </summary>
    Text,

    /// <summary>
    /// Input only receives numbers
    /// </summary>
    Numbers,

    /// <summary>
    /// Input can receive numbers or text
    /// </summary>
    AlphaNumeric,

    /// <summary>
    /// Input is expected to be an email style format
    /// </summary>
    Email,
    
    /// <summary>
    /// Input is expected to be a phone number style format
    /// </summary>
    PhoneNumber
}
