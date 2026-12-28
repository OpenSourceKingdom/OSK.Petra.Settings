using OSK.Petra.Settings.Models;
using System.Collections.Generic;

namespace OSK.Petra.Settings.Ports;

/// <summary>
/// Provides the choices for a setting when they're only known while the game runs, such as screen resolutions.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Use it for a setting with <see cref="Attributes.SingleChoiceSettingAttribute{TValue}.ChoiceProvider"/>.</item>
/// <item>If the provider's type is registered in the service collection, the registered one is used. Otherwise one is created, with its constructor's dependencies taken from the service collection.</item>
/// </list>
/// </remarks>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public interface ISettingChoiceProvider<TValue>
{
    /// <summary>
    /// Gets the choices the setting can be set to, in the order to show them.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This is called each time a workspace is opened, so a workspace that's already open keeps the choices it started with.</item>
    /// <item>A saved value that's no longer one of the choices is replaced by the default.</item>
    /// </list>
    /// </remarks>
    IEnumerable<SettingChoice<TValue>> GetChoices();
}
