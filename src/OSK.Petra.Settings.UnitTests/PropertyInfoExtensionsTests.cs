using OSK.Petra.Settings.UnitTests._Helpers;

namespace OSK.Petra.Settings.UnitTests;

public class PropertyInfoExtensionsTests
{
    #region GetPropertyType

    [Theory]
    [InlineData(typeof(TestNullableSettings), nameof(TestNullableSettings.Limit), typeof(int))]
    [InlineData(typeof(TestGameSettings), nameof(TestGameSettings.StartingGold), typeof(int))]
    [InlineData(typeof(TestGameSettings), nameof(TestGameSettings.PlayerName), typeof(string))]
    public void GetPropertyType_Property_ReturnsTypeWithoutNullable(Type settingsType, string propertyName, Type expectedType)
    {
        // Arrange
        var property = settingsType.GetProperty(propertyName)!;

        // Act
        var propertyType = property.GetPropertyType();

        // Assert
        Assert.Equal(expectedType, propertyType);
    }

    #endregion
}
