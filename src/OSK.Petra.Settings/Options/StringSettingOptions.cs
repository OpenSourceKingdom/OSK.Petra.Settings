using System;

namespace OSK.Petra.Settings.Options;

public class StringSettingOptions: ISettingOptions
{
    #region Static

    public static StringSettingOptions Default => new()
    {
        IsSensitive = false,
        AllowEmpty = true,
        AllowNull = true,
        MinLength = null,
        MaxLength = null,
        ValidationPattern = null,
        ValidationFailedMessage = null
    };

    #endregion

    #region Variables

    public bool AllowNull {  get; init; }

    public bool AllowEmpty { get; init; }
   
    public int? MinLength { get; init; }

    public int? MaxLength { get; init; }

    public bool IsSensitive { get; init; }

    public string? ValidationPattern { get; init; }

    public string? ValidationFailedMessage { get; init; }

    #endregion

    #region Helpers

    public void Validate()
    {
        if (MinLength.HasValue && MaxLength.HasValue && MinLength > MaxLength)
        {
            throw new ArgumentException($"The string setting min length {MinLength.Value} can not be greater than the max length {MaxLength.Value}");
        }
    }

    #endregion
}
