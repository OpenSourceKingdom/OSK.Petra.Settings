using OSK.Petra.Settings.Models;
using OSK.Petra.Settings.Options;

namespace OSK.Petra.Settings.UnitTests.Models;

public class StringSettingTests
{
    #region Validate

    [Theory]
    [InlineData(null, true, false, true)]
    [InlineData(null, false, true, false)]
    [InlineData("", false, true, true)]
    [InlineData("", true, false, false)]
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
    [InlineData("abc", true)]
    [InlineData("abcde", true)]
    [InlineData("abcdef", false)]
    public void Validate_MinAndMaxLength_OnlyAcceptsLengthsInRange(string value, bool expectedIsSuccessful)
    {
        // Arrange
        var setting = BuildSetting(new() { MinLength = 2, MaxLength = 5 });

        // Act
        var output = setting.Validate(value);

        // Assert
        Assert.Equal(expectedIsSuccessful, output.IsSuccessful);
    }

    #endregion

    #region Helpers

    private static StringSetting BuildSetting(StringSettingOptions options)
        => new("Player Name", StringInputType.AlphaNumeric, options: options);

    #endregion
}