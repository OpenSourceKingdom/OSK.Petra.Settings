namespace OSK.Petra.Settings.Models;

/// <summary>
/// A number setting, for code that doesn't know the type of the value, such as UI components.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Very large or very precise numbers can lose accuracy, because a <c>double</c> can't hold every <c>long</c> or <c>decimal</c> exactly.</item>
/// </list>
/// </remarks>
public interface INumericSetting : ISetting
{
    /// <summary>
    /// The lowest allowed value, or null for no limit.
    /// </summary>
    double? Min { get; }

    /// <summary>
    /// The highest allowed value, or null for no limit.
    /// </summary>
    double? Max { get; }

    /// <summary>
    /// Whether the setting's type can only hold whole numbers.
    /// </summary>
    bool IsWholeNumber { get; }

    /// <summary>
    /// Converts a number to the setting's type, so it can be used with <see cref="ISettingHandle.SetValue"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>The number is rounded if the type only holds whole numbers, and limited to what the type can hold.</item>
    /// <item>The result isn't validated, so the setting can still reject it.</item>
    /// </list>
    /// </remarks>
    /// <param name="value">The number to convert.</param>
    object ConvertValue(double value);
}
