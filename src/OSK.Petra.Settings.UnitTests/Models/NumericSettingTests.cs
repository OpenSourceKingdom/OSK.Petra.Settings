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
