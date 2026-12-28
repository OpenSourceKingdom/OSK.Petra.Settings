using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests.Models;

public class SingleChoiceSettingTests
{
    #region Validate

    [Theory]
    [InlineData(30, true)]
    [InlineData(60, true)]
    [InlineData(45, false)]
    public void Validate_Choices_OnlyAcceptsTheirValues(int value, bool expectedIsSuccessful)
    {
        // Arrange
        var setting = new SingleChoiceSetting<int>("Frame Limit", [new() { Value = 30 }, new() { Value = 60 }]);

        // Act
        var output = setting.Validate(value);

        // Assert
        Assert.Equal(expectedIsSuccessful, output.IsSuccessful);
    }

    [Fact]
    public void Validate_NullChoices_ReturnsError()
    {
        // Arrange
        var setting = new SingleChoiceSetting<int>("Frame Limit", null);

        // Act
        var output = setting.Validate(30);

        // Assert
        Assert.False(output.IsSuccessful);
    }

    #endregion
}
