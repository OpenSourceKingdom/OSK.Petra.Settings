using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests.Attributes;

public class NumericSettingAttributeTests
{
    #region GetOptions

    [Fact]
    public void GetOptions_NoLimitsSet_ReturnsNullLimits()
    {
        // Arrange
        var attribute = new NumericSettingAttribute<int>();

        // Act
        var options = attribute.GetOptions();

        // Assert
        Assert.Null(options.Min);
        Assert.Null(options.Max);
        Assert.Equal(NumericRangeValidationType.All, options.RangeValidation);
    }

    [Fact]
    public void GetOptions_AllValuesSet_ReturnsSameValues()
    {
        // Arrange
        var attribute = new NumericSettingAttribute<int> { Min = 0, Max = 5, RangeValidation = NumericRangeValidationType.NonZero };

        // Act
        var options = attribute.GetOptions();

        // Assert
        Assert.Equal(0, options.Min);
        Assert.Equal(5, options.Max);
        Assert.Equal(NumericRangeValidationType.NonZero, options.RangeValidation);
    }

    #endregion
}
