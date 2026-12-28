using OSK.Operations.Outputs;
using OSK.Operations.Outputs.Models;
using System;
using System.Text.RegularExpressions;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.Models;

/// <summary>
/// A text setting.
/// </summary>
public class StringSetting: Setting<string, StringSettingOptions>
{
    #region Variables

    /// <summary>
    /// The kind of text the setting accepts.
    /// </summary>
    public StringInputType InputType { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a setting without a description or category.
    /// </summary>
    public StringSetting(string name, StringInputType inputType, string? defaultValue = null, StringSettingOptions? options = null)
        : this(name, inputType, null, null, defaultValue, options)
    {

    }

    /// <summary>
    /// Creates a setting without a category.
    /// </summary>
    public StringSetting(string name, StringInputType inputType, string? description, string? defaultValue = null, StringSettingOptions? options = null)
        : this(name, inputType, description, null, defaultValue, options)
    {
    }

    /// <summary>
    /// Creates a setting.
    /// </summary>
    /// <param name="inputType">The kind of text the setting accepts.</param>
    /// <param name="name">The display name.</param>
    /// <param name="description">Explains the setting to the player.</param>
    /// <param name="category">A category to organize settings by.</param>
    /// <param name="defaultValue">The default value.</param>
    /// <param name="options">The values the setting accepts, or null to accept any length, null and empty values.</param>
    /// <exception cref="ArgumentException">The name is empty, or the options contradict each other.</exception>
    public StringSetting(string name, StringInputType inputType, string? description, string? category, string? defaultValue = null, StringSettingOptions? options = null)
        : base(name, description, category, defaultValue, options ?? StringSettingOptions.Default)
    {
        InputType = inputType;
    }

    #endregion

    #region Setting Overrides

    /// <inheritdoc/>
    public override Output Validate(string? value)
    {
        if (value is null && !Options.AllowNull)
        {
            return Out.InvalidRequest($"Setting {Name} can not be null.");
        }
        if (value is not null && string.IsNullOrWhiteSpace(value) && !Options.AllowEmpty)
        {
            return Out.InvalidRequest($"Setting {Name} can not be empty.");
        }

        if (Options.MinLength.HasValue && (value is null || value.Length < Options.MinLength)) 
        {
            return Out.InvalidRequest($"Setting {Name} requires a min length of {Options.MinLength} but was {value?.Length ?? 0}");
        }
        if (Options.MaxLength.HasValue && value is not null && value.Length > Options.MaxLength)
        {
            return Out.InvalidRequest($"Setting {Name} requires a max length of {Options.MaxLength} but was {value.Length}");
        }

        // The input patterns all need at least one character, so allowed null/empty values can't be checked against them
        if (string.IsNullOrWhiteSpace(value))
        {
            return Out.Success();
        }

        var regexValidationData = GetValidationParameters(InputType, Options);
        if (!Regex.IsMatch(value, regexValidationData.ValidationPattern))
        {
            return Out.InvalidRequest(regexValidationData.ErrorMessage);
        }
        
        return Out.Success();
    }

    #endregion

    #region Helpers

    private (string ValidationPattern, string ErrorMessage) GetValidationParameters(StringInputType inputType, StringSettingOptions options)
    {
        var defaultInputValidationData = inputType switch
        {
            StringInputType.Text => (@"^[\p{L} ]+$", "Input must only contain text characters."),
            StringInputType.Numbers => (@"^\d+$", "Input must only contain numeric characters."),
            StringInputType.AlphaNumeric => (@"^[\p{L}\d]+$", "Input must only contain numeric or text characters."),
            StringInputType.Email => (@"^[^@\s]+@[^@\s]+\.[^@\s]+$", "Input must be in the form of an email."),
            StringInputType.PhoneNumber => (@"^[\d\+\-\(\) ]+$", "Input must be in the form of a phone number."),
            StringInputType.Any => (string.Empty, "Input is not in the expected format."),

            _ => throw new NotImplementedException($"The input type {inputType} does not have a default regex pattern.")
        };

        return (options.ValidationPattern ?? defaultInputValidationData.Item1, options.ValidationFailedMessage ?? defaultInputValidationData.Item2);
    }

    #endregion
}
