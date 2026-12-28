using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.UnitTests.Models;

public class NumericSettingTests
{
    #region NumericSetting

    [Fact]
    public void NumericSetting_MinGreaterThanMax_ThrowsArgumentException()
    {
        // Arrange/Act/Assert
        Assert.Throws<ArgumentException>(() => new NumericSetting<int>("Gold", options: new() { Min = 2, Max = 1 }));
    }

    #endregion

    #region Min

    [Fact]
    public void Min_LimitSetOrMissing_ReturnsLimitOrNull()
    {
        // Arrange
        INumericSetting limited = new NumericSetting<int>("Gold", options: new() { Min = 5 });
        INumericSetting unlimited = new NumericSetting<int>("Gold");

        // Act
        var limits = new[] { limited.Min, unlimited.Min };

        // Assert
        Assert.Equal([5d, null], limits);
    }

    #endregion

    #region Max

    [Fact]
    public void Max_LimitSetOrMissing_ReturnsLimitOrNull()
    {
        // Arrange
        INumericSetting limited = new NumericSetting<decimal>("Price", options: new() { Max = 1.5m });
        INumericSetting unlimited = new NumericSetting<decimal>("Price");

        // Act
        var limits = new[] { limited.Max, unlimited.Max };

        // Assert
        Assert.Equal([1.5d, null], limits);
    }

    #endregion

    #region ConvertValue

    [Theory]
    [InlineData(2.4, 2)]
    [InlineData(2.5, 3)]
    [InlineData(-2.5, -3)]
    [InlineData(1e300, int.MaxValue)]
    [InlineData(-1e300, int.MinValue)]
    public void ConvertValue_WholeNumberSetting_RoundsAndLimitsToType(double value, int expectedValue)
    {
        // Arrange
        var setting = new NumericSetting<int>("Gold");

        // Act
        var convertedValue = setting.ConvertValue(value);

        // Assert
        Assert.True(setting.IsWholeNumber);
        Assert.Equal(expectedValue, Assert.IsType<int>(convertedValue));
    }

    [Fact]
    public void ConvertValue_DecimalSetting_KeepsDecimals()
    {
        // Arrange
        var setting = new NumericSetting<decimal>("Price");

        // Act
        var convertedValue = setting.ConvertValue(1.25);

        // Assert
        Assert.False(setting.IsWholeNumber);
        Assert.Equal(1.25m, Assert.IsType<decimal>(convertedValue));
    }

    #endregion

    #region Validate

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void Validate_MinAndMax_OnlyAcceptsValuesInRange(int value, bool expectedIsSuccessful)
    {
        // Arrange
        var setting = new NumericSetting<int>("Gold", options: new() { Min = 0, Max = 10 });

        // Act
        var output = setting.Validate(value);

        // Assert
        Assert.Equal(expectedIsSuccessful, output.IsSuccessful);
    }

    [Theory]
    [InlineData(NumericRangeValidationType.All, true, true, true)]
    [InlineData(NumericRangeValidationType.LessThanZero, true, false, false)]
    [InlineData(NumericRangeValidationType.LessThanOrEqualToZero, true, true, false)]
    [InlineData(NumericRangeValidationType.Zero, false, true, false)]
    [InlineData(NumericRangeValidationType.NonZero, true, false, true)]
    [InlineData(NumericRangeValidationType.GreaterThanOrEqualToZero, false, true, true)]
    [InlineData(NumericRangeValidationType.GreaterThanZero, false, false, true)]
    public void Validate_RangeValidation_ComparesValueToZero(NumericRangeValidationType rangeValidation, bool acceptsNegative, bool acceptsZero, bool acceptsPositive)
    {
        // Arrange
        var setting = new NumericSetting<int>("Gold", options: new() { RangeValidation = rangeValidation });

        // Act
        var results = new[] { -1, 0, 1 }.Select(value => setting.Validate(value).IsSuccessful);

        // Assert
        Assert.Equal([acceptsNegative, acceptsZero, acceptsPositive], results);
    }

    #endregion
}
