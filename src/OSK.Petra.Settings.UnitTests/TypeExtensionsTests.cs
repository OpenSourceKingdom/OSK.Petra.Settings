namespace OSK.Petra.Settings.UnitTests;

public class TypeExtensionsTests
{
    #region IsNumericType

    [Theory]
    [InlineData(typeof(int), true)]
    [InlineData(typeof(float), true)]
    [InlineData(typeof(decimal), true)]
    [InlineData(typeof(int?), true)]
    [InlineData(typeof(bool), false)]
    [InlineData(typeof(char), false)]
    [InlineData(typeof(string), false)]
    [InlineData(typeof(DateTime), false)]
    public void IsNumericType_Type_ReturnsWhetherItIsANumber(Type type, bool expectedResult)
    {
        // Arrange

        // Act
        var result = type.IsNumericType();

        // Assert
        Assert.Equal(expectedResult, result);
    }

    #endregion
}
