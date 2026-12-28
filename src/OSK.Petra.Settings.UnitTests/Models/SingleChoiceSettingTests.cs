using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests.Models;

public class SingleChoiceSettingTests
{
    #region Validate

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