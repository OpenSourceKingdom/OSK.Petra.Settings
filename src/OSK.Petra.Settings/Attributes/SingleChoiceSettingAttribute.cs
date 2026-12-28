namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Describes a setting that can only be set to one of a fixed list of choices.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Add a <see cref="ChoiceAttribute{TValue}"/> to the property for each choice.</item>
/// <item>The default is the choice marked with <see cref="ChoiceAttribute{TValue}.IsDefault"/>, then the one matching the property's initial value, then the first one.</item>
/// </list>
/// </remarks>
/// <typeparam name="TValue">The type of the property.</typeparam>
public class SingleChoiceSettingAttribute<TValue>: GameSettingAttribute
{
}
