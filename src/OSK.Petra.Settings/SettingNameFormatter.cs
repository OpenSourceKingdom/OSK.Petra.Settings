using System.Text.RegularExpressions;

namespace OSK.Petra.Settings;

public static class SettingNameFormatter
{
    #region Variables

    private static readonly Regex PascalSplitRegEx = new(@"(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z]|\d+)", RegexOptions.Compiled);

    #endregion

    #region Api

    public static string FormatName(string name)
    {
        var splitName = PascalSplitRegEx.Replace(name, " $1");
        splitName = splitName.Trim();

        return char.ToUpper(splitName[0]) + splitName.Substring(1);
    }

    #endregion
}
