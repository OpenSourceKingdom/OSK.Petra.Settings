using System.Collections.Generic;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A setting that can only be set to one of a list of choices, for code that doesn't know the type of the value, such as UI components.
/// </summary>
public interface ISingleChoiceSetting : ISetting
{
    /// <summary>
    /// Gets the choices, in the order to show them.
    /// </summary>
    IReadOnlyCollection<ISettingChoice> GetChoices();
}
