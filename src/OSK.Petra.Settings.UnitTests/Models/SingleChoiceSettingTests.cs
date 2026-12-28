using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests.Models;

public class SingleChoiceSettingTests
{
    #region GetChoices

    [Fact]
    public void GetChoices_TypedChoices_ReturnsTheirDetailsAndRawValuesInOrder()
    {
        // Arrange
        ISingleChoiceSetting setting = new SingleChoiceSetting<int>("Frame Limit", [new() { Name = "Slow", Description = "Saves power", Value = 30 }, new() { Name = "Fast", Value = 60 }]);

        // Act
        var choices = setting.GetChoices();

        // Assert
        Assert.Equal(["Slow", "Fast"], choices.Select(choice => choice.Name));
        Assert.Equal(["Saves power", null], choices.Select(choice => choice.Description));
        Assert.Equal([30, 60], choices.Select(choice => choice.GetRawValue()));
    }

    [Fact]
    public void GetChoices_NullChoices_ReturnsEmpty()
    {
        // Arrange
        var setting = new SingleChoiceSetting<int>("Frame Limit", null);

        // Act
        var choices = setting.GetChoices();

        // Assert
        Assert.Empty(choices);
    }

    #endregion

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
