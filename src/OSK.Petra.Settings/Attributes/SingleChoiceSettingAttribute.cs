using System;

namespace OSK.Petra.Settings.Attributes;

/// <summary>
/// Describes a setting that can only be set to one of a list of choices.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>For choices that are known in advance, add a <see cref="ChoiceAttribute{TValue}"/> to the property for each one.</item>
/// <item>For choices that are only known while the game runs, set <see cref="ChoiceProvider"/>. A setting can't use both.</item>
/// <item>The default is the choice marked as the default, then the one matching the property's initial value, then the first one.</item>
/// <item>A property with this attribute is always a single setting, even if its type is a class or struct that would otherwise be a group of settings.</item>
/// </list>
/// </remarks>
/// <typeparam name="TValue">The type of the property.</typeparam>
public class SingleChoiceSettingAttribute<TValue>: GameSettingAttribute
{
    /// <summary>
    /// The <see cref="Ports.ISettingChoiceProvider{TValue}"/> to get the choices from, instead of <see cref="ChoiceAttribute{TValue}"/>.
    /// </summary>
    public Type? ChoiceProvider { get; set; }
}
