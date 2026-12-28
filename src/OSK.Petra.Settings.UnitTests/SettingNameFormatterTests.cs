namespace OSK.Petra.Settings.UnitTests;

public class SettingNameFormatterTests
{
    #region FormatName

    [Theory]
    [InlineData("Volume", "Volume")]
    [InlineData("MasterVolume", "Master Volume")]
    [InlineData("masterVolume", "Master Volume")]
    [InlineData("VSync", "V Sync")]
    [InlineData("MaxFPS", "Max FPS")]
    [InlineData("Player2Name", "Player 2 Name")]
    public void FormatName_PropertyName_SplitsWords(string name, string expectedName)
    {
        // Arrange

        // Act
        var formattedName = SettingNameFormatter.FormatName(name);

        // Assert
        Assert.Equal(expectedName, formattedName);
    }

    #endregion
}
