using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A setting that can only be set to one of a list of choices.
/// </summary>
/// <typeparam name="TValue">The type of the setting's value.</typeparam>
public class SingleChoiceSetting<TValue> : Setting<TValue>, ISingleChoiceSetting
{
    #region Variables

    /// <summary>
    /// The values the setting can be set to.
    /// </summary>
    public IReadOnlyCollection<SettingChoice<TValue>> Choices { get; }
    
    private readonly HashSet<TValue> _validChoices;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a setting without a description or category.
    /// </summary>
    public SingleChoiceSetting(string name, IEnumerable<SettingChoice<TValue>>? choices, TValue? defaultValue = default)
        : this(name, null, null, choices, defaultValue)
    {

    }

    /// <summary>
    /// Creates a setting without a category.
    /// </summary>
    public SingleChoiceSetting(string name, string? description, IEnumerable<SettingChoice<TValue>>? choices, TValue? defaultValue = default)
        : this(name, description, null, choices, defaultValue)
    {
    }

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <param name="choices">The values the setting can be set to.</param>
    public SingleChoiceSetting(string name, string? description, string? category, IEnumerable<SettingChoice<TValue>>? choices, TValue? defaultValue = default)
        : base(name, description, category, defaultValue)
    {
        Choices = choices is null ? [] : [.. choices];
        _validChoices = [.. Choices.Select(choice => choice.Value)];
    }

    #endregion

    #region ISingleChoiceSetting

    /// <inheritdoc/>
    public IReadOnlyCollection<ISettingChoice> GetChoices()
        => Choices;

    #endregion

    #region Setting Overrides
    
    /// <inheritdoc/>
    public override Output Validate(TValue value)
    {
        return _validChoices.Contains(value)
            ? Out.Success()
            : Out.InvalidRequest($"The setting {Name} must be one of [ {string.Join(", ", _validChoices)} ].");
    }

    #endregion
}
