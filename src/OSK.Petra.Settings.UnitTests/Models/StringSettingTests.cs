using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.UnitTests.Models;

public class StringSettingTests
{
    #region StringSetting

    [Fact]
    public void StringSetting_MinLengthGreaterThanMaxLength_ThrowsArgumentException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentException>(() => BuildSetting(new() { MinLength = 2, MaxLength = 1 }));
    }

    #endregion

    #region Validate

    [Theory]
    [InlineData(null, true, false, true)]
    [InlineData(null, false, true, false)]
    [InlineData("", false, true, true)]
    [InlineData("", true, false, false)]
    [InlineData(" ", false, true, true)]
    [InlineData(" ", true, false, false)]
    public void Validate_NullOrEmptyValue_MatchesAllowedOptions(string? value, bool allowNull, bool allowEmpty, bool expectedIsSuccessful)
    {
        // Arrange
        var setting = BuildSetting(new() { AllowNull = allowNull, AllowEmpty = allowEmpty });

        // Act
        var output = setting.Validate(value);

        // Assert
        Assert.Equal(expectedIsSuccessful, output.IsSuccessful);
    }

    [Theory]
    [InlineData("a", false)]
    [InlineData("ab", true)]
    [InlineData("abcde", true)]
    [InlineData("abcdef", false)]
    [InlineData(null, false)]
    public void Validate_MinAndMaxLength_OnlyAcceptsLengthsInRange(string? value, bool expectedIsSuccessful)
    {
        // Arrange
        var setting = BuildSetting(new() { AllowNull = true, MinLength = 2, MaxLength = 5 });

        // Act
        var output = setting.Validate(value);

        // Assert
        Assert.Equal(expectedIsSuccessful, output.IsSuccessful);
    }

    [Theory]
    [InlineData(StringInputType.Text, "two words", true)]
    [InlineData(StringInputType.Text, "abc1", false)]
    [InlineData(StringInputType.Numbers, "123", true)]
    [InlineData(StringInputType.Numbers, "12a", false)]
    [InlineData(StringInputType.AlphaNumeric, "abc123", true)]
    [InlineData(StringInputType.AlphaNumeric, "two words", false)]
    [InlineData(StringInputType.Email, "a@b.com", true)]
    [InlineData(StringInputType.Email, "a@b", false)]
    [InlineData(StringInputType.PhoneNumber, "+1 (555) 123-4567", true)]
    [InlineData(StringInputType.PhoneNumber, "call me", false)]
    public void Validate_InputType_OnlyAcceptsMatchingText(StringInputType inputType, string value, bool expectedIsSuccessful)
    {
        // Arrange
        var setting = BuildSetting(StringSettingOptions.Default, inputType);

        // Act
        var output = setting.Validate(value);

        // Assert
        Assert.Equal(expectedIsSuccessful, output.IsSuccessful);
    }

    [Fact]
    public void Validate_CustomPatternMatches_OverridesInputType()
    {
        // Arrange
        var setting = BuildSetting(new() { ValidationPattern = "^#[0-9a-f]{6}$" });

        // Act
        var output = setting.Validate("#00ff00");

        // Assert
        Assert.True(output.IsSuccessful);
    }

    [Fact]
    public void Validate_CustomPatternDoesNotMatch_ReturnsCustomMessage()
    {
        // Arrange
        var setting = BuildSetting(new() { ValidationPattern = "^#[0-9a-f]{6}$", ValidationFailedMessage = "Must be a color" });

        // Act
        var output = setting.Validate("green");

        // Assert
        Assert.Equal(["Must be a color"], output.ErrorInformation.Messages);
    }

    #endregion

    #region Helpers

    private static StringSetting BuildSetting(StringSettingOptions options, StringInputType inputType = StringInputType.AlphaNumeric)
        => new("Player Name", inputType, options: options);

    #endregion
}
