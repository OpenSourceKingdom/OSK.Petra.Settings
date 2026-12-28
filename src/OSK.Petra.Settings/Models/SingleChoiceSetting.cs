using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Settings.Models;

public class SingleChoiceSetting<TValue> : Setting<TValue>
{
    #region Variables

    public IReadOnlyCollection<SettingChoice<TValue>> Choices { get; }
    
    private readonly HashSet<TValue> _validChoices;

    #endregion

    #region Constructors

    public SingleChoiceSetting(string name, IEnumerable<SettingChoice<TValue>>? choices, TValue? defaultValue = default)
        : this(name, null, null, choices, defaultValue)
    {

    }

    public SingleChoiceSetting(string name, string? description, IEnumerable<SettingChoice<TValue>>? choices, TValue? defaultValue = default)
        : this(name, description, null, choices, defaultValue)
    {
    }

    public SingleChoiceSetting(string name, string? description, string? category, IEnumerable<SettingChoice<TValue>>? choices, TValue? defaultValue = default)
        : base(name, description, category, defaultValue)
    {
        Choices = choices is null ? [] : [.. choices];
        _validChoices = [.. Choices.Select(choice => choice.Value)];
    }

    #endregion

    #region Setting Overrides
    
    public override Output Validate(TValue value)
    {
        return _validChoices.Contains(value)
            ? Out.Success()
            : Out.InvalidRequest($"The setting {Name} must be one of [ {string.Join(", ", _validChoices)} ].");
    }

    #endregion
}
