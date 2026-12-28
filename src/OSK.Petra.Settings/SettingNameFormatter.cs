using System.Text.RegularExpressions;

namespace OSK.Petra.Settings;

/// <summary>
/// Creates display names from property names.
/// </summary>
public static class SettingNameFormatter
{
    #region Variables

    private static readonly Regex PascalSplitRegEx = new(@"(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z]|\d+)", RegexOptions.Compiled);

    #endregion

    #region Api

    /// <summary>
    /// Splits a Pascal case name into words, for example <c>MasterVolume</c> becomes <c>Master Volume</c>.
    /// </summary>
    public static string FormatName(string name)
    {
        var splitName = PascalSplitRegEx.Replace(name, " $1");
        splitName = splitName.Trim();

        return char.ToUpper(splitName[0]) + splitName.Substring(1);
    }

    #endregion
}
