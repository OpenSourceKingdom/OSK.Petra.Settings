using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Attributes;

public class StringSettingAttribute: GameSettingAttribute<string>
{
    #region Variables

    private int? _minLength;
    private int? _maxLength;

    public bool AllowNull { get; set; }

    public bool AllowEmpty { get; set; }

    public int MinLength
    {
        get => _minLength.GetValueOrDefault();
        set => _minLength = value;
    }

    public int MaxLength
    {
        get => _maxLength.GetValueOrDefault();
        set => _maxLength = value;
    }

    public StringInputType InputType { get; set; } = StringInputType.AlphaNumeric;
    
    public bool IsSensitive { get; set; }

    public string? ValidationPattern { get; set; }

    public string? ValidationFailedMessage { get; set; }

    #endregion

    #region Helpers

    public StringSettingOptions GetOptions()
        => new()
        {
            MaxLength = _maxLength,
            MinLength = _minLength,
            AllowEmpty = AllowEmpty,
            AllowNull = AllowNull,
            IsSensitive = IsSensitive,
            ValidationPattern = ValidationPattern,
            ValidationFailedMessage = ValidationFailedMessage
        };

    #endregion
}
