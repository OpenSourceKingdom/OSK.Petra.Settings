using OSK.Petra.Settings.Attributes;

namespace OSK.Petra.Settings.UnitTests.Attributes;

public class StringSettingAttributeTests
{
    #region GetOptions

    [Fact]
    public void GetOptions_NothingSet_ReturnsNoLimitsAndRequiresValue()
    {
        // Arrange
        var attribute = new StringSettingAttribute();

        // Act
        var options = attribute.GetOptions();

        // Assert
        Assert.Null(options.MinLength);
        Assert.Null(options.MaxLength);
        Assert.False(options.AllowNull);
        Assert.False(options.AllowEmpty);
    }

    [Fact]
    public void GetOptions_AllValuesSet_ReturnsSameValues()
    {
        // Arrange
        var attribute = new StringSettingAttribute
        {
            AllowNull = true,
            AllowEmpty = true,
            MinLength = 2,
            MaxLength = 5,
            IsSensitive = true,
            ValidationPattern = "^a",
            ValidationFailedMessage = "Must start with a"
        };

        // Act
        var options = attribute.GetOptions();

        // Assert
        Assert.True(options.AllowNull);
        Assert.True(options.AllowEmpty);
        Assert.Equal(2, options.MinLength);
        Assert.Equal(5, options.MaxLength);
        Assert.True(options.IsSensitive);
        Assert.Equal("^a", options.ValidationPattern);
        Assert.Equal("Must start with a", options.ValidationFailedMessage);
    }

    #endregion
}
