using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests.Models;

public class BooleanSettingTests
{
    #region Variables

    private readonly BooleanSetting _setting;

    #endregion

    #region Constructors

    public BooleanSettingTests()
    {
        _setting = new BooleanSetting("V Sync", true);
    }

    #endregion

    #region BooleanSetting

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void BooleanSetting_EmptyName_ThrowsArgumentException(string? name)
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentException>(() => new BooleanSetting(name!));
    }

    #endregion

    #region GetDefaultValue

    [Fact]
    public void GetDefaultValue_DefaultIsTrue_ReturnsTrue()
    {
        // Arrange

        // Act
        var defaultValue = _setting.GetDefaultValue();

        // Assert
        Assert.Equal(true, defaultValue);
    }

    #endregion

    #region Validate

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_AnyValue_ReturnsSuccess(bool value)
    {
        // Arrange

        // Act
        var output = _setting.Validate(value);

        // Assert
        Assert.True(output.IsSuccessful);
    }

    #endregion
}
